using backEnd.Contracts.User;
using FluentValidation;

namespace backEnd.Validators
{
    public class IdentityLoginRequestValidator:AbstractValidator<IdentityLoginRequest>
    {
        public IdentityLoginRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().Length(3,50).EmailAddress().WithMessage("Email cannot be empty and must be as Email address");
            RuleFor(x => x.Password).NotEmpty().Length(6,50).WithMessage("Password cannot be empty and must be from 6 to 50 characters");
        }
    }
}
