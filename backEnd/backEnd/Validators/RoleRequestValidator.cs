using backEnd.Contracts.User;
using FluentValidation;

namespace backEnd.Validators
{
    public class RoleRequestValidator:AbstractValidator<RoleRequest>
    {
        public RoleRequestValidator()
        {
            RuleFor(x => x.id).NotEmpty();
            RuleFor(x => x.role).NotEmpty();
        }
    }
}
