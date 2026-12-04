using MovieLog.Models;

namespace MovieLog.Tests;

[TestFixture]
public class SearchResultTests
{
    // omdb sends total as text "215" becomes 215
    [Test]
    public void TotalCount_Text_ReturnsNumber()
    {
        SearchResult result = new SearchResult { TotalResults = "215" };

        Assert.That(result.TotalCount, Is.EqualTo(215));
    }

    // total missing gives 0
    [Test]
    public void TotalCount_Missing_ReturnsZero()
    {
        SearchResult result = new SearchResult();

        Assert.That(result.TotalCount, Is.EqualTo(0));
    }

    // if nothing is found there is no "Search" list
    [Test]
    public void NothingFound_SearchListIsNull()
    {
        SearchResult result = new SearchResult();

        Assert.That(result.Search, Is.Null);
    }
}