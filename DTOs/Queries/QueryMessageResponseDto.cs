
namespace Employee.API.DTOs.Queries
{
    public class QueryMessageResponseDto
    {
        public int Id { get; set; }

        public int SenderUserId { get; set; }

        public string SenderName { get; set; } = string.Empty;

        public string SenderRole { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }
    }
}
