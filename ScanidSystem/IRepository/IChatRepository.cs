using ScanidSystem.Models;

namespace ScanidSystem.IRepository
{
    public interface IChatRepository
    {
        Task<long> GetOrCreateConversationAsync(
        long schoolId,
        long staffUserId,
        long schoolUserId
    );

        Task SendMessageAsync(
            long conversationId,
            long senderUserId,
            string messageText
        );

        Task<List<ChatMessageDto>> GetMessagesAsync(
            long conversationId,
            int pageNumber,
            int pageSize
        );

        Task MarkMessagesReadAsync(
            long conversationId,
            long userId
        );

        Task DeleteMessageAsync(
            long messageId,
            long userId
        );
    }
}
