using Application.Abstractions.Messaging;

namespace Application.User.Register
{
    public sealed record RegisterUserCommand(
        string UserName,
        string EmailId,
        string PhoneNo,
        string Password,
        DateTime DateOfBirth
    ) : ICommand<Guid>;
}
