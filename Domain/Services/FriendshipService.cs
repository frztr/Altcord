using Domain.Aggregates.UserAggregate;
using Domain.Events;

namespace Domain;

public class FriendshipService
{
    public void AddFriend(User from, User to)
    {
        if (!to.IncomingRequests.Contains(from.Id))
            throw new Exception("Заявка от данного пользователя не найдена.");
        if (!(to.Friends.Count < 1000))
            throw new Exception("Друзей не может быть более 1000.");
        from.Friends.Add(to.Id);
        to.Friends.Add(from.Id);
        from.OutcomingRequests.Remove(to.Id);
        to.IncomingRequests.Remove(from.Id);
        DomainEventPublisher.Run(new FriendRequestStatusChanged(from.Id, to.Id, FriendRequestStatus.ACCEPTED));
    }

    public void DeleteFriendRequest(User from, User to)
    {
        if (!to.IncomingRequests.Contains(from.Id))
            throw new Exception("Заявка от данного пользователя не найдена.");
        to.IncomingRequests.Remove(from.Id);
        from.OutcomingRequests.Remove(to.Id);
        DomainEventPublisher.Run(new FriendRequestStatusChanged(from.Id, to.Id, FriendRequestStatus.DECLINED));
    }

    public void SendFriendRequest(User from,User to)
    {
        if (from.Id == to.Id)
            throw new Exception("Отправитель заявки и получатель не должны совпадать.");
        if (from.Friends.Contains(to.Id))
            throw new Exception("Пользователи уже друзья.");
        if (from.OutcomingRequests.Contains(to.Id))
            throw new Exception("Заявка данному пользователю уже отправлена.");
        if (from.IncomingRequests.Contains(to.Id))
            throw new Exception("Заявка от данного пользователя к текущему существует.");
        if (!(to.IncomingRequests.Count < 500))
            throw new Exception("Пользователь не может получать заявки.");
        if (!(from.OutcomingRequests.Count < 500))
            throw new Exception("Данный пользователь не может отправлять заявки.");
        from.OutcomingRequests.Add(to.Id);
        to.IncomingRequests.Add(from.Id);
        DomainEventPublisher.Run(new FriendRequestStatusChanged(from.Id, to.Id, FriendRequestStatus.SENT));
    }
}