import { Component, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule, NgForm } from '@angular/forms';
import { finalize } from 'rxjs';
import { MovieDisplay } from '../Models/MovieDisplay';
import { AuthService } from '../Services/auth-service';

export interface SuggestResponse {
  title: string;
  status: 'Approved' | 'Pending' | string;
}

@Component({
  selector: 'app-suggestions-page',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './suggestion-page.html',
  styleUrl: './suggestion-page.css',
})
export class SuggestionsPage {
  private http = inject(HttpClient);
  authService = inject(AuthService);

  private readonly movieUrl = 'https://localhost:7098/api/Movie';
  private readonly suggestionUrl = 'https://localhost:7098/api/MovieSuggestion';

  // Списки даних для обох ролей
  adminSuggestions = signal<MovieDisplay[]>([]);
  userSuggestions = signal<SuggestResponse[]>([]);

  // Стани UI
  isLoading = signal<boolean>(true);
  isSubmitting = signal<boolean>(false);
  isFormVisible = signal<boolean>(false);

  statusMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  // Модель форми пропозиції фільму (CreateMovieRequest)
  newMovie = this.getEmptyForm();

  constructor() {
    this.loadData();
  }

  loadData(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    if (this.authService.isAdmin()) {
      // Адмін отримує всі пропозиції на модерацію
      this.http
        .get<MovieDisplay[]>(`${this.suggestionUrl}/suggestions`)
        .pipe(finalize(() => this.isLoading.set(false)))
        .subscribe({
          next: (data) => this.adminSuggestions.set(data),
          error: (err) => {
            this.errorMessage.set('Не вдалося завантажити список пропозицій.');
            console.error(err);
          },
        });
    } else {
      // Звичайний користувач отримує статуси своїх пропозицій
      const userId = this.authService.currentUser()?.id;
      if (!userId) {
        this.isLoading.set(false);
        this.errorMessage.set('Не вдалося визначити ID користувача з токена.');
        return;
      }

      this.http
        .get<SuggestResponse[]>(`${this.suggestionUrl}/suggestions/${userId}`)
        .pipe(finalize(() => this.isLoading.set(false)))
        .subscribe({
          next: (data) => this.userSuggestions.set(data),
          error: (err) => {
            this.errorMessage.set('Не вдалося завантажити ваші пропозиції.');
            console.error(err);
          },
        });
    }
  }

  // --- ДІЇ КОРИСТУВАЧА (Role = "User") ---

  submitSuggestion(form: NgForm): void {
    if (form.invalid) return;

    this.isSubmitting.set(true);
    this.clearAlerts();

    const userId = this.authService.currentUser()?.id;
    const payload = {
      ...this.newMovie,
      UserId: userId, 
    };

    this.http
      .post<boolean>(`${this.suggestionUrl}/suggest`, payload)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: () => {
          this.statusMessage.set('Дякуємо! Вашу пропозицію відправлено на розгляд адміністратору.');
          this.newMovie = this.getEmptyForm();
          form.resetForm(this.newMovie);
          this.isFormVisible.set(false);
          this.loadData(); 
        },
        error: (err) => {
          this.errorMessage.set(this.extractErrorMessage(err, 'Не вдалося відправити пропозицію.'));
        },
      });
  }

  // --- ДІЇ АДМІНА (Role = "Admin") ---

  approveSuggestion(movieId: number): void {
    this.clearAlerts();

    this.http
      .patch(`${this.suggestionUrl}/publish/${movieId}`, {}, { responseType: 'text' })
      .subscribe({
        next: () => {
          this.adminSuggestions.set(this.adminSuggestions().filter((m) => m.id !== movieId));
          this.statusMessage.set('Фільм затверджено та опубліковано в каталозі!');
        },
        error: (err) => {
          this.errorMessage.set(this.extractErrorMessage(err, 'Помилка при публікації фільму.'));
        },
      });
  }

  rejectSuggestion(movieId: number): void {
    this.clearAlerts();

    this.http.delete(`${this.movieUrl}/${movieId}`).subscribe({
      next: () => {
        this.adminSuggestions.set(this.adminSuggestions().filter((m) => m.id !== movieId));
        this.statusMessage.set('Пропозицію відхилено та видалено.');
      },
      error: (err) => {
        this.errorMessage.set('Не вдалося видалити пропозицію.');
        console.error(err);
      },
    });
  }


  private getEmptyForm() {
    return {
      Title: '',
      Director: '',
      ReleaseYear: new Date().getFullYear(),
      Runtime: '',
      Genre: '',
      Country: '',
      PhotoPath: '',
      MoviePath: '',
      Description: '',
    };
  }

  private clearAlerts(): void {
    this.statusMessage.set(null);
    this.errorMessage.set(null);
  }

  private extractErrorMessage(err: any, fallback: string): string {
    if (err.status === 400 && Array.isArray(err.error)) {
      return err.error.map((e: any) => e.errorMessage || e.ErrorMessage).join(' ');
    }
    return typeof err.error === 'string' && err.error.length < 200 ? err.error : fallback;
  }
}