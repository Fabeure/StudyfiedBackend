using System.ComponentModel.DataAnnotations;

namespace StudyfiedBackend.Dtos
{
    public class ChatReplyRequest
    {
        [Required]
        public string Conversation { get; set; } = string.Empty;
    }
}
