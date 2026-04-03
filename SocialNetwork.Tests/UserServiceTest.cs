using Moq;
using SocialNetwork.BLL.Interfaces;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.DAL.Entities;
using SocialNetwork.DAL.Repositories.Interfaces;

namespace SocialNetwork.Tests;

[TestFixture]
public class UserServiceTest
{
    private Mock<IUserRepository> _userRepositoryMock;
    private Mock<IFriendRepository> _friendRepositoryMock;
    private Mock<IMessageService> _messageServiceMock;
    private UserService _userService;

    [SetUp]
    public void SetUp()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _friendRepositoryMock = new Mock<IFriendRepository>();
        _messageServiceMock = new Mock<IMessageService>();

        _userService = new UserService(
            _userRepositoryMock.Object,
            _friendRepositoryMock.Object,
            _messageServiceMock.Object
        );
    }

    [Test]
    public void FindByEmail_UserFound_ReturnsUser()
    {
        var email = "test@example.com";
        var userEntity = new UserEntity
        {
            id = 1,
            email = email,
            firstname = "John",
            lastname = "Doe",
            password = "password123"
        };

        _userRepositoryMock.Setup(r => r.FindByEmail(email)).Returns(userEntity);

        _messageServiceMock.Setup(m => m.GetIncomingMessagesByUserId(1)).Returns(new List<Message>());
        _messageServiceMock.Setup(m => m.GetOutcomingMessagesByUserId(1)).Returns(new List<Message>());

        var result = _userService.FindByEmail(email);

        Assert.NotNull(result);
        Assert.AreEqual(email, result.Email);
        Assert.AreEqual("John", result.FirstName);
        _userRepositoryMock.Verify(r => r.FindByEmail(email), Times.Once);
    }
}