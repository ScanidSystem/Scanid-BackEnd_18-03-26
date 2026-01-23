namespace ScanidSystem.Models
{
    public class StartConversationRequest
    {
        public long SchoolId { get; set; }
        public long StaffUserId { get; set; }
        public long SchoolUserId { get; set; }
    }

    public class SendMessageRequest
    {
        public long ConversationId { get; set; }
        public string MessageText { get; set; } = string.Empty;
    }

    public class ChatMessageDto
    {
        public long MessageId { get; set; }
        public long SenderUserId { get; set; }
        public string MessageText { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
