namespace MovieLog.Models
{
    // the reply from  ?s="movie name" e.g.
    // { "Search": [ {...}, {...} ], "totalResults": "531" }
    // if nothing is found there is no "Search" list, so Search is null
    public class SearchResult
    {
        public List<MovieSummary>? Search { get; set; }
        public string? TotalResults { get; set; } // OMDb sends this as text, not a number

        // total as a number (0 if missing)
        public int TotalCount
        {
            get
            {
                if (int.TryParse(TotalResults, out int total))
                {
                    return total;
                }
                return 0;
            }
        }
    }
}