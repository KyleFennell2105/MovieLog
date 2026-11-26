using System.ComponentModel.DataAnnotations;

namespace MovieLog.Models
{
    // how the search results can be ordered
    public enum SortOption
    {
        Relevance,
        TitleAZ,
        YearNewest,
        YearOldest
    }

    // what the user types into the search box
    public class SearchForm
    {
        [Required(ErrorMessage = "Please enter a film title")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Title must be 2 to 100 characters")]
        public string? Query { get; set; }
    }
}