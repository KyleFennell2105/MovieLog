using MovieLog.Models;

namespace MovieLog.Tests;

[TestFixture]
public class MovieSummaryTests
{
    [Test]
    public void HasPoster_RealUrl_IsTrue()
    {
        MovieSummary movie = new MovieSummary { Poster = "https://example.com/poster.jpg" };

        Assert.That(movie.HasPoster, Is.True);
    }

    // omdb sends "N/A" when a film has no poster
    [Test]
    public void HasPoster_NotAvailable_IsFalse()
    {
        MovieSummary movie = new MovieSummary { Poster = "N/A" };

        Assert.That(movie.HasPoster, Is.False);
    }

    // no poster value at all
    [Test]
    public void HasPoster_Null_IsFalse()
    {
        MovieSummary movie = new MovieSummary();

        Assert.That(movie.HasPoster, Is.False);
    }

    // string "2008" becomes the number 2008
    [Test]
    public void YearNumber_NormalYear_ReturnsNumber()
    {
        MovieSummary movie = new MovieSummary { Year = "2008" };

        Assert.That(movie.YearNumber, Is.EqualTo(2008));
    }

    // a range like "2010 to 2015" only uses the first year
    [Test]
    public void YearNumber_YearRange_ReturnsFirstYear()
    {
        MovieSummary movie = new MovieSummary { Year = "2010-2015" };

        Assert.That(movie.YearNumber, Is.EqualTo(2010));
    }

    // text that isn't a year gives 0
    [Test]
    public void YearNumber_NotAvailable_ReturnsZero()
    {
        MovieSummary movie = new MovieSummary { Year = "N/A" };

        Assert.That(movie.YearNumber, Is.EqualTo(0));
    }
}