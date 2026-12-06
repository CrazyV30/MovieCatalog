using backEnd.Contracts.User;
using FluentValidation;

namespace backEnd.Validators
{
    public class RefreshTokenRequestValidator:AbstractValidator<RefreshTokenRequest>
    {
        public RefreshTokenRequestValidator()
        {
            RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("RefreshToken is required").Length(64).WithMessage("RefreshToken must be 64 characters long");
        }
    }
}
