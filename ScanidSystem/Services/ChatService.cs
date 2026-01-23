using ScanidSystem.IRepository;
using ScanidSystem.Models;

namespace ScanidSystem.Services
{
    public class ChatService : IChatService
    {
        private readonly IChatRepository _repository;

        public ChatService(IChatRepository repository)
        {
            _repository = repository;
        }
        public Task DeleteMessageAsync(long messageId, long userId)
        => _repository.DeleteMessageAsync(messageId, userId);

        public Task<List<ChatMessageDto>> GetMessagesAsync(long conversationId, int page, int size)
        => _repository.GetMessagesAsync(conversationId, page, size);

        public Task MarkReadAsync(long conversationId, long userId)
       => _repository.MarkMessagesReadAsync(conversationId, userId);

        public Task SendMessageAsync(long userId, SendMessageRequest request)
        => _repository.SendMessageAsync(
            request.ConversationId,
            userId,
            request.MessageText);

        public Task<long> StartConversationAsync(StartConversationRequest request)
        => _repository.GetOrCreateConversationAsync(
            request.SchoolId,
            request.StaffUserId,
            request.SchoolUserId);

    }
}
