using System.ComponentModel.DataAnnotations;

namespace MovieLog.Models
{
    public enum LogStatus
    {
        WantToWatch,
        Watched
    }

    // a film in the user's log.
    public class LogEntry
    {
        public string? ImdbID { get; set; }
        public string? Title { get; set; }
        public string? Year { get; set; }

        public LogStatus Status { get; set; }

        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int? Rating { get; set; } // null means it hasnt been rated yet

        [StringLength(500, ErrorMessage = "Review must be 500 characters or less")]
        public string? Review { get; set; }
    }
}