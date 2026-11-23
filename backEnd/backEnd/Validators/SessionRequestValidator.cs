using backEnd.Contracts.Session;
using Bll.Services;
using BLL.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace backEnd.Validators
{
    public class SessionRequestValidator:AbstractValidator<SessionRequest>
    {
        private static readonly TimeZoneInfo KyivTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Kyiv");
        public SessionRequestValidator(MovieService movieService)
        {
            // 1. Перевірка існування фільму
            RuleFor(x => x.MovieId)
                .GreaterThan(0).WithMessage("ID фільму має бути більшим за 0.")
                .MustAsync(async (movieId, cancellationToken) => (await movieService.GetMovieById(movieId)) != null)
                .WithMessage("Обраний фільм не існує.");

            // 2. Назва залу
            RuleFor(x => x.HallName)
                .NotEmpty().WithMessage("Назва залу є обов'язковою.")
                .MaximumLength(100).WithMessage("Назва залу не може перевищувати 100 символів.");

            // 3. Ціна
            RuleFor(x => x.Price)
                .GreaterThanOrEqualTo(0).WithMessage("Ціна не може бути від'ємною.");

            // 4. Кількість місць
            RuleFor(x => x.AvailableSeats)
                .GreaterThanOrEqualTo(0).WithMessage("Кількість доступних місць не може бути від'ємною.");

            // 5. Час початку сеансу за київським часом (Europe/Kyiv)
            RuleFor(x => x.StartsAt)
                .NotEmpty().WithMessage("Дата та час початку сеансу є обов'язковими.")
                .Must(BeInFutureKyiv)
                .WithMessage("Час початку сеансу має бути в майбутньому (за київським часом, Europe/Kyiv).");
        }

        private static bool BeInFutureKyiv(DateTime startsAt)
        {
            var nowInKyiv = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, KyivTimeZone);

            var startsAtInKyiv = startsAt.Kind == DateTimeKind.Utc
                ? TimeZoneInfo.ConvertTimeFromUtc(startsAt, KyivTimeZone)
                : DateTime.SpecifyKind(startsAt, DateTimeKind.Unspecified);

            return startsAtInKyiv > nowInKyiv;
        }
    }
}
