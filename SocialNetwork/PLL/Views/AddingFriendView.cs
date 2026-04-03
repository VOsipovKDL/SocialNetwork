using SocialNetwork.BLL.Exceptions;
using SocialNetwork.BLL.Models;
using SocialNetwork.BLL.Services;
using SocialNetwork.PLL.Helpers;

namespace SocialNetwork.PLL.Views;

public class AddingFriendView
{
    UserService userService;
    public AddingFriendView(UserService userService)
    {
        this.userService = userService;
    }
    public void Show(User user)
    {
        try
        {
            var userAddingFriendData = new FriendAddingData();

            Console.WriteLine("Введите почтовый адрес пользователя которого хотите добавить в друзья: ");

            userAddingFriendData.FriendEmail = Console.ReadLine();
            userAddingFriendData.UserId = user.Id;

            this.userService.AddFriend(user, userAddingFriendData);

            SuccessMessage.Show("Вы успешно добавили пользователя в друзья!");
        }

        catch (UserNotFoundException)
        {
            AlertMessage.Show("Пользователя с указанным почтовым адресом не существует!");
        }

        catch (UserUnacceptableException)
        {
            AlertMessage.Show("Указанного пользователя нельзя добавить в друзья!");
        }

        catch (Exception)
        {
            AlertMessage.Show("Произоша ошибка при добавлении пользотваеля в друзья!");
        }

    }
}
