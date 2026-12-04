using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace MovieLog.E2ETests;

[TestFixture]
public class SearchTests : PageTest
{
    private const string AppUrl = "http://localhost:5158";

    // pressing Search with nothing typed shows the validation message
    [Test]
    public async Task EmptySearch_ShowsValidationMessage()
    {
        await Page.GotoAsync(AppUrl);

        await Page.GetByRole(AriaRole.Button, new() { Name = "Search", Exact = true }).ClickAsync();

        await Expect(Page.Locator(".validation-message")).ToBeVisibleAsync();
    }

    // a real search shows film cards
    [Test]
    public async Task Search_ShowsFilmCards()
    {
        await Page.GotoAsync(AppUrl);

        await Page.GetByLabel("Film title").FillAsync("Django");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search", Exact = true }).ClickAsync();

        // allow up to 15 seconds for the API to reply
        await Expect(Page.Locator(".card-title").First)
            .ToContainTextAsync("Django", new() { Timeout = 15000 });
    }

    // a title that doesn't exist shows the "no films" message
    [Test]
    public async Task Search_NothingFound_ShowsMessage()
    {
        await Page.GotoAsync(AppUrl);

        await Page.GetByLabel("Film title").FillAsync("zzzzqqxxzz");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search", Exact = true }).ClickAsync();

        await Expect(Page.GetByText("No films found"))
            .ToBeVisibleAsync(new() { Timeout = 15000 });
    }
}