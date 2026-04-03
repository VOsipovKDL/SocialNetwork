using SocialNetwork.BLL.Models;

namespace SocialNetwork.BLL.Interfaces;

public interface IMessageService
{
    public IEnumerable<Message> GetIncomingMessagesByUserId(int recipientId);

    public IEnumerable<Message> GetOutcomingMessagesByUserId(int senderId);

    public void SendMessage(MessageSendingData messageSendingData);
}
