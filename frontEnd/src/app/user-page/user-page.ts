import { Component, inject, signal } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { FormsModule, NgForm } from '@angular/forms';
import { finalize } from 'rxjs';
import { AuthService } from '../Services/auth-service';
import { environment } from '../environment';

export interface UserResponse {
  id: string;
  userName: string;
  email: string;
  city: string;
  favoriteGenre: string;
  role: string;
}

@Component({
  selector: 'app-user-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './user-page.html',
  styleUrl: './user-page.css',
})
export class UserPage {
  private http = inject(HttpClient);
  authService = inject(AuthService);

  private readonly userUrl = `${environment.apiUrl}/api/Profile`;

  // Дані поточного профілю
  currentProfile = signal<UserResponse | null>(null);
  isLoadingProfile = signal<boolean>(true);

  // Стани відкриття форм (за замовчуванням приховані)
  isEditingProfile = signal<boolean>(false);
  isChangingPasswordForm = signal<boolean>(false);

  // Стани відправки запитів
  isUpdatingProfile = signal<boolean>(false);
  isChangingPassword = signal<boolean>(false);

  // Сповіщення
  statusMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  // Модель редагування профілю (UpdateUserRequest)
  editModel = {
    UserName: '',
    City: '',
    FavoriteGenre: '',
  };

  // Модель зміни пароля (ChangePasswordRequest)
  passwordModel = {
    CurrentPassword: '',
    NewPassword: '',
    ConfirmPassword: '',
  };

  // --- Стан панелі адміністратора ---
  usersList = signal<UserResponse[]>([]);
  selectedUser = signal<UserResponse | null>(null);
  isLoadingUsers = signal<boolean>(false);

  searchName = signal<string>('');
  searchEmail = signal<string>('');
  roleInput = signal<string>('Admin');

  constructor() {
    this.loadMyProfile();
    if (this.authService.isAdmin()) {
      this.loadAllUsers();
    }
  }

  // =========================================================
  // 1. ОСОБИСТИЙ ПРОФІЛЬ
  // =========================================================

  loadMyProfile(): void {
    const userId = this.authService.currentUser()?.id;
    if (!userId) {
      this.isLoadingProfile.set(false);
      this.errorMessage.set('Не вдалося визначити ID поточного користувача.');
      return;
    }

    this.isLoadingProfile.set(true);

    this.http
      .get<UserResponse>(`${this.userUrl}/byId/${userId}`)
      .pipe(finalize(() => this.isLoadingProfile.set(false)))
      .subscribe({
        next: (data) => {
          this.currentProfile.set(data);
          this.syncEditModel(data);
        },
        error: (err) => {
          this.errorMessage.set('Не вдалося завантажити дані профілю.');
          console.error(err);
        },
      });
  }

  openEditProfile(): void {
    const profile = this.currentProfile();
    if (profile) {
      this.syncEditModel(profile);
    }
    this.isChangingPasswordForm.set(false);
    this.isEditingProfile.set(true);
    this.clearAlerts();
  }

  cancelEditProfile(): void {
    this.isEditingProfile.set(false);
    this.clearAlerts();
  }

  openChangePassword(): void {
    this.passwordModel = {
      CurrentPassword: '',
      NewPassword: '',
      ConfirmPassword: '',
    };
    this.isEditingProfile.set(false);
    this.isChangingPasswordForm.set(true);
    this.clearAlerts();
  }

  cancelChangePassword(): void {
    this.isChangingPasswordForm.set(false);
    this.clearAlerts();
  }

  updateProfile(form: NgForm): void {
    if (form.invalid) return;

    this.isUpdatingProfile.set(true);
    this.clearAlerts();

    this.http
      .put(`${this.userUrl}/update`, this.editModel, { responseType: 'text' })
      .pipe(finalize(() => this.isUpdatingProfile.set(false)))
      .subscribe({
        next: () => {
          this.statusMessage.set('Особисті дані успішно оновлено.');
          this.isEditingProfile.set(false);
          this.loadMyProfile();
        },
        error: (err) => {
          this.errorMessage.set(this.extractError(err, 'Не вдалося оновити профіль.'));
        },
      });
  }

  changePassword(form: NgForm): void {
    if (form.invalid) return;

    if (this.passwordModel.NewPassword !== this.passwordModel.ConfirmPassword) {
      this.errorMessage.set('Новий пароль та підтвердження не збігаються.');
      return;
    }

    this.isChangingPassword.set(true);
    this.clearAlerts();

    this.http
      .post(`${this.userUrl}/changePassword`, this.passwordModel, { responseType: 'text' })
      .pipe(finalize(() => this.isChangingPassword.set(false)))
      .subscribe({
        next: () => {
          this.statusMessage.set('Пароль успішно змінено.');
          this.isChangingPasswordForm.set(false);
          this.passwordModel = {
            CurrentPassword: '',
            NewPassword: '',
            ConfirmPassword: '',
          };
          form.resetForm(this.passwordModel);
        },
        error: (err) => {
          this.errorMessage.set(
            this.extractError(err, 'Не вдалося змінити пароль. Перевірте поточний пароль.')
          );
        },
      });
  }

  // =========================================================
  // 2. ПАНЕЛЬ АДМІНІСТРАТОРА
  // =========================================================

  loadAllUsers(): void {
    this.isLoadingUsers.set(true);

    this.http
      .get<UserResponse[]>(this.userUrl)
      .pipe(finalize(() => this.isLoadingUsers.set(false)))
      .subscribe({
        next: (data) => this.usersList.set(data),
        error: (err) => {
          this.errorMessage.set('Помилка завантаження списку користувачів.');
          console.error(err);
        },
      });
  }

  searchUsers(): void {
    const email = this.searchEmail().trim();
    const name = this.searchName().trim();

    if (!email && !name) {
      this.loadAllUsers();
      return;
    }

    this.isLoadingUsers.set(true);
    let params = new HttpParams();
    if (email) params = params.set('email', email);
    if (name) params = params.set('name', name);

    this.http
      .get<UserResponse[]>(`${this.userUrl}/search`, { params })
      .pipe(finalize(() => this.isLoadingUsers.set(false)))
      .subscribe({
        next: (data) => this.usersList.set(data),
        error: (err) => {
          this.errorMessage.set('Помилка під час пошуку користувачів.');
          console.error(err);
        },
      });
  }

  resetSearch(): void {
    this.searchEmail.set('');
    this.searchName.set('');
    this.loadAllUsers();
  }

  viewUserDetails(userId: string): void {
    this.clearAlerts();

    this.http.get<UserResponse>(`${this.userUrl}/byId/${userId}`).subscribe({
      next: (user) => this.selectedUser.set(user),
      error: (err) => {
        this.errorMessage.set(this.extractError(err, 'Користувача не знайдено.'));
      },
    });
  }

  assignRole(): void {
    const target = this.selectedUser();
    const role = this.roleInput().trim();
    if (!target || !role) return;

    this.clearAlerts();

    this.http
      .post(`${this.userUrl}/addRole`, { id: target.id, role }, { responseType: 'text' })
      .subscribe({
        next: () => {
          this.statusMessage.set(`Роль "${role}" успішно призначено для ${target.userName}.`);
          this.loadAllUsers();
          this.viewUserDetails(target.id);
        },
        error: (err) => {
          this.errorMessage.set(this.extractError(err, 'Не вдалося призначити роль.'));
        },
      });
  }

  removeRole(roleToRemove?: string): void {
    const target = this.selectedUser();
    const role = (roleToRemove ?? this.roleInput()).trim();

    if (!target || !role) return;

    // Перевіряємо, чи взагалі є така роль у користувача
    const currentRoles = this.getUserRoles(target);
    if (!currentRoles.some((r) => r.toLowerCase() === role.toLowerCase())) {
      this.errorMessage.set(`У користувача ${target.userName} немає ролі "${role}".`);
      return;
    }

    this.clearAlerts();

    this.http
      .delete(`${this.userUrl}/removeRole`, {
        body: { id: target.id, role },
        responseType: 'text',
      })
      .subscribe({
        next: () => {
          this.statusMessage.set(`Роль "${role}" успішно видалено у ${target.userName}.`);
          this.loadAllUsers();
          this.viewUserDetails(target.id);
        },
        error: (err) => {
          this.errorMessage.set(this.extractError(err, `Не вдалося видалити роль "${role}".`));
        },
      });
  }

  // --- Допоміжні методи ---

  // Перетворює рядок "Admin, User" у масив ["Admin", "User"]
  getUserRoles(user: UserResponse | null): string[] {
    if (!user?.role) return [];

    return user.role
      .split(',')
      .map((r) => r.trim())
      .filter(Boolean);
  }

  private syncEditModel(data: UserResponse): void {
    this.editModel = {
      UserName: data.userName || '',
      City: data.city || '',
      FavoriteGenre: data.favoriteGenre || '',
    };
  }

  private clearAlerts(): void {
    this.statusMessage.set(null);
    this.errorMessage.set(null);
  }

  private extractError(err: any, fallback: string): string {
    let parsed = err.error;
    if (typeof parsed === 'string') {
      try {
        parsed = JSON.parse(parsed);
      } catch {
        return parsed.length < 200 ? parsed : fallback;
      }
    }
    if (err.status === 400 && Array.isArray(parsed)) {
      return parsed.map((e: any) => e.errorMessage || e.ErrorMessage).join(' ');
    }
    return fallback;
  }
}