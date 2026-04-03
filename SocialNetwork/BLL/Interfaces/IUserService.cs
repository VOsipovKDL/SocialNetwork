using SocialNetwork.BLL.Models;

namespace SocialNetwork.BLL.Interfaces;

public interface IUserService
{
    public void Register(UserRegistrationData userRegistrationData);

    public User Authenticate(UserAuthenticationData userAuthenticationData);

    public User FindByEmail(string email);

    public User FindById(int id);

    public void Update(User user);

    public IEnumerable<User> GetFriendsByUserId(int userId);

    public void AddFriend(User user, FriendAddingData userAddingFriendData);
}
