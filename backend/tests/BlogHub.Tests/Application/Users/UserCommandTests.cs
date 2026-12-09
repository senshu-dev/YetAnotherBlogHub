using BlogHub.Application.Common.Interfaces;
using BlogHub.Application.Users.Commands.CreateUser;
using BlogHub.Application.Users.Commands.DeleteUser;

namespace BlogHub.Tests.Application.Users;

public sealed class UserCommandTests
{
    [Fact]
    public async Task CreateUser_WhenUserIsNew_AddsUser()
    {
        var repository = A.Fake<IUserRepository>();
        var userId = Guid.NewGuid();

        A.CallTo(() => repository.GetAsync(userId, A<CancellationToken>._))
            .Returns((User?)null);

        var handler = new CreateUserCommandHandler(repository);

        var id = await handler.Handle(
            new CreateUserCommand(userId, "alice"),
            CancellationToken.None);

        id.Should().Be(userId);

        A.CallTo(() => repository.AddAsync(
                A<User>.That.Matches(user => user.Id == userId && user.Name == "alice"),
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task CreateUser_WhenUserExists_UpdatesName()
    {
        var user = TestData.NewUser(name: "old-name");
        var repository = A.Fake<IUserRepository>();

        A.CallTo(() => repository.GetAsync(user.Id, A<CancellationToken>._))
            .Returns(user);

        var handler = new CreateUserCommandHandler(repository);

        var id = await handler.Handle(
            new CreateUserCommand(user.Id, "new-name"),
            CancellationToken.None);

        id.Should().Be(user.Id);
        user.Name.Should().Be("new-name");

        A.CallTo(() => repository.UpdateAsync(user, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();

        A.CallTo(() => repository.AddAsync(A<User>._, A<CancellationToken>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task DeleteUser_WhenUserMissing_IsIdempotent()
    {
        var repository = A.Fake<IUserRepository>();
        var userId = Guid.NewGuid();

        A.CallTo(() => repository.GetAsync(userId, A<CancellationToken>._))
            .Returns((User?)null);

        var handler = new DeleteUserCommandHandler(repository);

        var id = await handler.Handle(
            new DeleteUserCommand(userId),
            CancellationToken.None);

        id.Should().Be(userId);

        A.CallTo(() => repository.DeleteAsync(A<User>._, A<CancellationToken>._))
            .MustNotHaveHappened();
    }
}
