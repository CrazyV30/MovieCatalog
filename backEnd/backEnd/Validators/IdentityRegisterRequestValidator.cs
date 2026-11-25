using backEnd.Contracts.User;
using FluentValidation;

namespace backEnd.Validators
{
    public class IdentityRegisterRequestValidator:AbstractValidator<IdentityRegisterRequest>
    {
        public IdentityRegisterRequestValidator()
        {
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Uncorrect email");
            RuleFor(x => x.UserName).NotEmpty().Length(3,30).Must(x => !x.Contains("  ")).WithMessage("Too long Surname and cannot contains whitespaces");
            RuleFor(x => x.Password).NotEmpty().Length(6, 20).WithMessage("Too short or too long password");
            RuleFor(x => x.ConfirmPassword).NotEmpty().Equal(x => x.Password).WithMessage("ConfPassword must be equal to Password");
            RuleFor(x => x.City).NotEmpty().Length(2,30).WithMessage("Too long City");
            RuleFor(x => x.FavoriteGenre).NotEmpty().Length(2,20).WithMessage("Too long genre");
        }
    }
}
