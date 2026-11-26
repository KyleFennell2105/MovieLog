namespace MovieLog.Models
{
    // one film in a list of search results
    // property names match the JSON from OMDb (Title, Year, imdbID, Type, Poster)
    public class MovieSummary
    {
        public string? Title { get; set; }
        public string? Year { get; set; }
        public string? ImdbID { get; set; }
        public string? Poster { get; set; }

        // OMDb sends "N/A" when a film has no poster
        public bool HasPoster
        {
            get { return !string.IsNullOrWhiteSpace(Poster) && Poster != "N/A"; }
        }

        // year as a number so we can sort on it e.g. "2008" -> 2008
        public int YearNumber
        {
            get
            {
                if (Year != null && Year.Length >= 4 && int.TryParse(Year.Substring(0, 4), out int year))
                {
                    return year;
                }
                return 0;
            }
        }
    }
}