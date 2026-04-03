using SocialNetwork.DAL.Entities;
using SocialNetwork.DAL.Repositories.Interfaces;

namespace SocialNetwork.DAL.Repositories;

public class FriendRepository : BaseRepository, IFriendRepository
{
    public IEnumerable<FriendEntity> FindAllByUserId(int userId)
    {
        return Query<FriendEntity>(@"select * from friends where user_id = :user_id", new { user_id = userId });
    }

    public FriendEntity CheckFriendAdding(int userId, int friendId)
    {
        return QueryFirstOrDefault<FriendEntity>(@"select * from friends where (user_id = :user_id and friend_id = :friend_id) or (friend_id = :user_id and user_id = :friend_id)", new { user_id = userId, friend_id = friendId });
    }

    public int Create(FriendEntity friendEntity)
    {
        return Execute(@"insert into friends (user_id,friend_id) values (:user_id,:friend_id)", friendEntity);
    }

    public int Delete(int id)
    {
        return Execute(@"delete from friends where id = :id_p", new { id_p = id });
    }
}
