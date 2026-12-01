import { DatePipe } from '@angular/common';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { AuthService } from '../Services/auth-service';
import { Session } from '../Models/Session';
import { MovieDisplay } from '../Models/MovieDisplay';
import { SessionFormModel } from '../Models/SessionPost';
import { finalize } from 'rxjs';
import { environment } from '../environment';

@Component({
  imports: [DatePipe, FormsModule],
  selector: 'app-session-page',
  styleUrl: './session-page.css',
  templateUrl: './session-page.html',
})
export class SessionPage {
  private http = inject(HttpClient);
  authService = inject(AuthService);

  private readonly sessionUrl = `${environment.apiUrl}/api/Session`;
  private readonly movieUrl = `${environment.apiUrl}/api/Movie`;

  sessions = signal<Session[]>([]);
  availableMovies = signal<MovieDisplay[]>([]);

  isLoading = signal<boolean>(true);
  isSubmitting = signal<boolean>(false);
  isFormVisible = signal<boolean>(false);
  editingSessionId = signal<number | null>(null);

  statusMessage = signal<string | null>(null);
  errorMessage = signal<string | null>(null);
  serverFieldErrors = signal<Record<string, string>>({});

  // Значення фільтрів
  filterDate = signal<string>('');
  filterMaxPrice = signal<number | null>(null);

  formModel: SessionFormModel = this.getEmptyForm();
  
  // Перевірка, чи обраний час у майбутньому за київським часом (Europe/Kyiv)
  isKyivFuture(dateTimeLocal: string): boolean {
    if (!dateTimeLocal) return true; // Порожнє поле перевіряє required

    const selectedTime = new Date(dateTimeLocal).getTime();
    // Отримуємо поточний час у часовому поясі Europe/Kyiv
    const kyivNowStr = new Date().toLocaleString('sv-SE', { timeZone: 'Europe/Kyiv' });
    const kyivNowTime = new Date(kyivNowStr.replace(' ', 'T')).getTime();

    return selectedTime > kyivNowTime;
  }
  // Сортуємо отримані з бекенду сеанси від найближчого
  sortedSessions = computed(() => {
    return [...this.sessions()].sort(
      (a, b) => new Date(a.startsAt).getTime() - new Date(b.startsAt).getTime()
    );
  });

  constructor() {
    this.loadSessions();
    this.loadMovies();
  }

  // Завантаження з передачею filterDate та filterMaxPrice на GET /api/Session
  loadSessions(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    let params = new HttpParams();

    if (this.filterDate()) {
      params = params.set('filterDate', this.filterDate());
    }

    if (this.filterMaxPrice() !== null && this.filterMaxPrice()! >= 0) {
      params = params.set('filterMaxPrice', this.filterMaxPrice()!.toString());
    }

    this.http
      .get<Session[]>(this.sessionUrl, { params })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (data) => {
          this.sessions.set(data);
        },
        error: (err) => {
          // Бекенд повертає 404, коли за фільтром знайдено 0 сеансів
          if (err.status === 404) {
            this.sessions.set([]);
            return;
          }

          this.errorMessage.set('Не вдалося завантажити розклад сеансів.');
          console.error('Помилка завантаження сеансів:', err);
        },
      });
  }

  // Викликається при зміні дати або ціни у фільтрах
  onFilterChange(): void {
    this.loadSessions();
  }

  resetFilters(): void {
    this.filterDate.set('');
    this.filterMaxPrice.set(null);
    this.loadSessions();
  }
  

  // 2. Отримання списку фільмів для селекту в адмін-панелі (GET /api/Movie)
  loadMovies(): void {
    this.http.get<MovieDisplay[]>(this.movieUrl).subscribe({
      next: (data) => this.availableMovies.set(data),
      error: (err) => console.error('Помилка завантаження списку фільмів:', err),
    });
  }

  // 3. Відкриття форми створення
  openCreateForm(): void {
    this.editingSessionId.set(null);
    this.formModel = this.getEmptyForm();
    this.isFormVisible.set(true);
    this.clearAlerts();
  }

  // 4. Відкриття форми редагування
  openEditForm(session: Session): void {
    this.editingSessionId.set(session.id);

    // Знаходимо ID фільму зі списку завантажених фільмів за назвою
    const matchedMovie = this.availableMovies().find(
      (m) => m.title.toLowerCase() === session.movieTitle.toLowerCase()
    );

    this.formModel = {
      Id: session.id,
      MovieId: matchedMovie ? matchedMovie.id : null,
      StartsAt: this.toDateTimeLocalString(new Date(session.startsAt)),
      HallName: session.hallName,
      Price: session.price,
      AvailableSeats: session.availableSeats,
    };

    this.isFormVisible.set(true);
    this.clearAlerts();
  }

  closeForm(): void {
    this.isFormVisible.set(false);
    this.editingSessionId.set(null);
  }

  // 5. Збереження (POST /api/Session або PUT /api/Session/{id})
  saveSession(form: NgForm): void {
    if (form.invalid || !this.formModel.MovieId) return;

    this.isSubmitting.set(true);
    this.clearAlerts();

    const payload = {
      movieId: this.formModel.MovieId,
      startsAt: new Date(this.formModel.StartsAt).toISOString(),
      hallName: this.formModel.HallName.trim(),
      price: Number(this.formModel.Price),
      availableSeats: Number(this.formModel.AvailableSeats),
    };

    const editId = this.editingSessionId();

    if (editId) {
      // Редагування (PUT)
      this.http
        .put(`${this.sessionUrl}/${editId}`, { id: editId, ...payload }, { responseType: 'text' })
        .pipe(finalize(() => this.isSubmitting.set(false)))
        .subscribe({
          next: () => {
            this.statusMessage.set('Сеанс успішно оновлено.');
            this.closeForm();
            this.loadSessions(); // Перезавантажуємо актуальні дані з БД
          },
          error: (err) => {
            if (err.status === 400 && Array.isArray(err.error)) {
              const fieldMap: Record<string, string> = {};
              for (const item of err.error) {
                const prop = item.propertyName || item.PropertyName;
                const msg = item.errorMessage || item.ErrorMessage;
                if (prop && msg && !fieldMap[prop]) {
                  fieldMap[prop] = msg;
                }
              }
              this.serverFieldErrors.set(fieldMap);
            }
            this.errorMessage.set(this.extractErrorMessage(err, 'Перевірте правильність заповнення форми.'));
          },
        });
    } else {
      // Створення (POST)
      this.http
        .post(this.sessionUrl, payload, { responseType: 'text' })
        .pipe(finalize(() => this.isSubmitting.set(false)))
        .subscribe({
          next: () => {
            this.statusMessage.set('Новий сеанс успішно додано в афішу.');
            this.closeForm();
            this.loadSessions();
          },
          error: (err) => {
            if (err.status === 400 && Array.isArray(err.error)) {
              const fieldMap: Record<string, string> = {};
              for (const item of err.error) {
                const prop = item.propertyName || item.PropertyName;
                const msg = item.errorMessage || item.ErrorMessage;
                if (prop && msg && !fieldMap[prop]) {
                  fieldMap[prop] = msg;
                }
              }
              this.serverFieldErrors.set(fieldMap);
            }
            this.errorMessage.set(this.extractErrorMessage(err, 'Перевірте правильність заповнення форми.'));
          }
        });
    }
  }

  // 6. Видалення сеансу (DELETE /api/Session/{id})
  deleteSession(id: number): void {
    this.clearAlerts();

    this.http.delete(`${this.sessionUrl}/${id}`).subscribe({
      next: () => {
        this.sessions.set(this.sessions().filter((s) => s.id !== id));
        this.statusMessage.set('Сеанс видалено.');
      },
      error: (err) => {
        this.errorMessage.set(this.extractErrorMessage(err, 'Помилка при видаленні сеансу.'));
      },
    });
  }
  // --- Допоміжні методи ---

  private getEmptyForm(): SessionFormModel {
    return {
      MovieId: null,
      StartsAt: '',
      HallName: '',
      Price: null,
      AvailableSeats: null,
    };
  }

  private clearAlerts(): void {
    this.statusMessage.set(null);
    this.errorMessage.set(null);
  }

  // Форматування дати для <input type="date"> (YYYY-MM-DD у локальному часі)
  private toDateInputString(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  // Форматування дати для <input type="datetime-local"> (YYYY-MM-DDTHH:mm)
  private toDateTimeLocalString(date: Date): string {
    const datePart = this.toDateInputString(date);
    const hours = String(date.getHours()).padStart(2, '0');
    const minutes = String(date.getMinutes()).padStart(2, '0');
    return `${datePart}T${hours}:${minutes}`;
  }

  // Обробка помилок валідації FluentValidation з ASP.NET Core (400 BadRequest)
  private extractErrorMessage(err: any, fallback: string): string {
    if (err.status === 400 && Array.isArray(err.error)) {
      return err.error.map((e: any) => e.errorMessage || e.ErrorMessage).join(' ');
    }
    if (typeof err.error === 'string' && err.error.length < 200) {
      return err.error;
    }
    return fallback;
  }
  
}
