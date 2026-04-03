using SocialNetwork.BLL.Exceptions;
using SocialNetwork.BLL.Interfaces;
using SocialNetwork.BLL.Models;
using SocialNetwork.DAL.Entities;
using SocialNetwork.DAL.Repositories;
using SocialNetwork.DAL.Repositories.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.BLL.Services;

public class UserService : IUserService
{
    IMessageService _messageService;
    IUserRepository _userRepository;
    IFriendRepository _friendRepository;

    public UserService()
    {
        _userRepository = new UserRepository();
        _friendRepository = new FriendRepository();
        _messageService = new MessageService();
    }

    public UserService(IUserRepository userRepository, IFriendRepository friendRepository, IMessageService messageService)
    {
        _userRepository = userRepository;
        _friendRepository = friendRepository;
        _messageService = messageService;
    }

    public void Register(UserRegistrationData userRegistrationData)
    {
        if (String.IsNullOrEmpty(userRegistrationData.FirstName))
            throw new ArgumentNullException();

        if (String.IsNullOrEmpty(userRegistrationData.LastName))
            throw new ArgumentNullException();

        if (String.IsNullOrEmpty(userRegistrationData.Password))
            throw new ArgumentNullException();

        if (String.IsNullOrEmpty(userRegistrationData.Email))
            throw new ArgumentNullException();

        if (userRegistrationData.Password.Length < 8)
            throw new ArgumentNullException();

        if (!new EmailAddressAttribute().IsValid(userRegistrationData.Email))
            throw new ArgumentNullException();

        if (_userRepository.FindByEmail(userRegistrationData.Email) != null)
            throw new ArgumentNullException();

        var userEntity = new UserEntity()
        {
            firstname = userRegistrationData.FirstName,
            lastname = userRegistrationData.LastName,
            password = userRegistrationData.Password,
            email = userRegistrationData.Email
        };

        if (_userRepository.Create(userEntity) == 0)
            throw new Exception();
    }

    public User Authenticate(UserAuthenticationData userAuthenticationData)
    {
        var findUserEntity = _userRepository.FindByEmail(userAuthenticationData.Email);
        if (findUserEntity is null) throw new UserNotFoundException();

        if (findUserEntity.password != userAuthenticationData.Password)
            throw new WrongPasswordException();

        return ConstructUserModel(findUserEntity);
    }

    public User FindByEmail(string email)
    {
        var findUserEntity = _userRepository.FindByEmail(email);
        if (findUserEntity is null) throw new UserNotFoundException();

        return ConstructUserModel(findUserEntity);
    }

    public User FindById(int id)
    {
        var findUserEntity = _userRepository.FindById(id);
        if (findUserEntity is null) throw new UserNotFoundException();

        return ConstructUserModel(findUserEntity);
    }

    public void Update(User user)
    {
        var updatableUserEntity = new UserEntity()
        {
            id = user.Id,
            firstname = user.FirstName,
            lastname = user.LastName,
            password = user.Password,
            email = user.Email,
            photo = user.Photo,
            favorite_movie = user.FavoriteMovie,
            favorite_book = user.FavoriteBook
        };

        if (_userRepository.Update(updatableUserEntity) == 0)
            throw new Exception();
    }

    public IEnumerable<User> GetFriendsByUserId(int userId)
    {
        return _friendRepository.FindAllByUserId(userId)
                .Select(friendsEntity => FindById(friendsEntity.friend_id));
    }

    public void AddFriend(User user, FriendAddingData userAddingFriendData)
    {
        var findUserEntity = _userRepository.FindByEmail(userAddingFriendData.FriendEmail);
        if (findUserEntity is null) throw new UserNotFoundException();

        if (user.Id == findUserEntity.id) throw new UserUnacceptableException();

        var findFriendEntity = _friendRepository.CheckFriendAdding(user.Id, findUserEntity.id);
        if (findFriendEntity is not null) throw new UserUnacceptableException();

        var friendEntity = new FriendEntity()
        {
            user_id = userAddingFriendData.UserId,
            friend_id = findUserEntity.id
        };

        if (_friendRepository.Create(friendEntity) == 0)
            throw new Exception();
    }

    private User ConstructUserModel(UserEntity userEntity)
    {
        var incomingMessages = _messageService.GetIncomingMessagesByUserId(userEntity.id);
        var outgoingMessages = _messageService.GetOutcomingMessagesByUserId(userEntity.id);
        var friends = GetFriendsByUserId(userEntity.id);

        return new User(userEntity.id,
                      userEntity.firstname,
                      userEntity.lastname,
                      userEntity.password,
                      userEntity.email,
                      userEntity.photo,
                      userEntity.favorite_movie,
                      userEntity.favorite_book,
                      incomingMessages,
                      outgoingMessages,
                      friends
                      );
    }
}
