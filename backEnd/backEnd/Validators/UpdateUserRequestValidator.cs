using backEnd.Contracts.User;
using FluentValidation;

namespace backEnd.Validators
{
    public class UpdateUserRequestValidator:AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserRequestValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().Length(2, 50);
            RuleFor(x => x.City).NotEmpty().Length(2, 20);
            RuleFor(x => x.FavoriteGenre).NotEmpty().Length(2, 20);
        }
    }
}
