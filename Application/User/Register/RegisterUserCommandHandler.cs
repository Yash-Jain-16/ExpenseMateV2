using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User.Register
{
    internal sealed class RegisterUserCommandHandler(IExpenseMateDbContext dbContext) : ICommandHandler<RegisterUserCommand, Guid>
    {
        public async Task<Result<Guid>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
        {
            if(await dbContext.UserProfile.AnyAsync(u => u.EmailId == command.EmailId,cancellationToken))
            {
                return Result.Failure<Guid>(UserErrors.EmailNotUnique);
            }

            var user = new Domain.Users.User
            {
                UserId = Guid.NewGuid(),
                UserName = command.UserName,
                EmailId = command.EmailId,
                PhoneNo = command.PhoneNo,
                DateOfBirth = command.DateOfBirth,
                DateAdded = DateTime.UtcNow,
                DateChanged = DateTime.UtcNow
            };

            await dbContext.UserProfile.AddAsync(user, cancellationToken);

            await dbContext.SaveChangesAsync(cancellationToken);

            return user.UserId;
        }
    }
}
