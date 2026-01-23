using ScanidSystem.Models;

namespace ScanidSystem.IRepository
{
    public interface IChatService
    {
        Task<long> StartConversationAsync(StartConversationRequest request);
        Task SendMessageAsync(long userId, SendMessageRequest request);
        Task<List<ChatMessageDto>> GetMessagesAsync(long conversationId, int page, int size);
        Task MarkReadAsync(long conversationId, long userId);
        Task DeleteMessageAsync(long messageId, long userId);
    }
}
