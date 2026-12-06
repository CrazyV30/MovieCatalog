using backEnd.Contracts.User;
using FluentValidation;

namespace backEnd.Validators
{
    public class ChangePasswordRequestValidator:AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {
            RuleFor(x => x.CurrentPassword).NotEmpty().Length(6, 20).WithMessage("Must be at least 6 to 20 characters");
            RuleFor(x => x.NewPassword).NotEmpty().Length(6, 20).WithMessage("Must be at least 6 to 20 characters");
            RuleFor(x => x.ConfirmPassword).NotEmpty().Length(6, 20).Matches(x=>x.NewPassword).WithMessage("Password must match new password");
        }
    }
}
