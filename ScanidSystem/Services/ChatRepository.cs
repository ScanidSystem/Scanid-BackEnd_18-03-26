using Microsoft.Data.SqlClient;
using ScanidSystem.Controllers;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using System.Data;

namespace ScanidSystem.Services
{
    public class ChatRepository : IChatRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;
        private readonly I_errorLogger _errorLogger;

        public ChatRepository(
            ISqlConnectionFactory connectionFactory,
            I_errorLogger errorLogger)
        {
            _connectionFactory = connectionFactory;
            _errorLogger = errorLogger;
        }
        public async Task DeleteMessageAsync(long messageId, long userId)
        {
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_DeleteChatMessage", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MessageId", messageId);
                cmd.Parameters.AddWithValue("@UserId", userId);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "ChatRepository.DeleteMessageAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    "SYSTEM"
                );
                throw;
            }
        }

        public async Task<List<ChatMessageDto>> GetMessagesAsync(long conversationId, int pageNumber, int pageSize)
        {
            var list = new List<ChatMessageDto>();

            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetChatMessages", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ConversationId", conversationId);
                cmd.Parameters.AddWithValue("@PageNumber", pageNumber);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                await con.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    list.Add(new ChatMessageDto
                    {
                        MessageId = reader.GetInt64("message_id"),
                        SenderUserId = reader.GetInt64("sender_user_id"),
                        MessageText = reader.GetString("message_text"),
                        IsRead = reader.GetBoolean("is_read"),
                        CreatedAt = reader.GetDateTime("created_at")
                    });
                }
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "ChatRepository.GetMessagesAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    "SYSTEM"
                );
                throw;
            }

            return list;
        }

        public async Task<long> GetOrCreateConversationAsync(long schoolId, long staffUserId, long schoolUserId)
        {
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_GetOrCreateConversation", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SchoolId", schoolId);
                cmd.Parameters.AddWithValue("@StaffUserId", staffUserId);
                cmd.Parameters.AddWithValue("@SchoolUserId", schoolUserId);

                await con.OpenAsync();
                return Convert.ToInt64(await cmd.ExecuteScalarAsync());
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "ChatRepository.GetOrCreateConversationAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    "SYSTEM"
                );
                throw;
            }
        }

        public async Task MarkMessagesReadAsync(long conversationId, long userId)
        {
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_MarkChatRead", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ConversationId", conversationId);
                cmd.Parameters.AddWithValue("@UserId", userId);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "ChatRepository.MarkMessagesReadAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    "SYSTEM"
                );
                throw;
            }
        }

        public async Task SendMessageAsync(long conversationId, long senderUserId, string messageText)
        {
            try
            {
                using var con = _connectionFactory.CreateConnection();
                using var cmd = new SqlCommand("sp_SendChatMessage", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ConversationId", conversationId);
                cmd.Parameters.AddWithValue("@SenderUserId", senderUserId);
                cmd.Parameters.AddWithValue("@MessageText", messageText);

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                await _errorLogger.LogAsync(
                    "ChatRepository.SendMessageAsync",
                    ex.Message,
                    ex.StackTrace ?? "",
                    "",
                    "SYSTEM"
                );
                throw;
            }
        }
    }
}
