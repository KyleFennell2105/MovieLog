using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace MovieLog.E2ETests;

[TestFixture]
public class LogTests : PageTest
{
    private const string AppUrl = "http://localhost:5158";

    // search for a film so the result cards are on the page
    private async Task SearchForDjango()
    {
        await Page.GotoAsync(AppUrl);
        await Page.GetByLabel("Film title").FillAsync("Django");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Search", Exact = true }).ClickAsync();
    }

    // clicking watched saves the film and shows a confirmation
    [Test]
    public async Task Watched_ShowsSavedMessage()
    {
        await SearchForDjango();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Watched", Exact = true }).First.ClickAsync();

        await Expect(Page.GetByText("Saved to your log")).ToBeVisibleAsync();
    }

    // a film saved from Discover appears on the My Log page
    [Test]
    public async Task SavedFilm_AppearsInMyLog()
    {
        await SearchForDjango();
        string title = await Page.Locator(".card-title").First.InnerTextAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Watched", Exact = true }).First.ClickAsync();

        await Page.GetByRole(AriaRole.Link, new() { Name = "My Log" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = title, Exact = true })).ToBeVisibleAsync();
    }

    // Remove takes the film out of My Log
    [Test]
    public async Task Remove_DeletesFilmFromMyLog()
    {
        await SearchForDjango();
        string title = await Page.Locator(".card-title").First.InnerTextAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Want to watch", Exact = true }).First.ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "My Log" }).ClickAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "Remove" }).ClickAsync();

        await Expect(Page.GetByRole(AriaRole.Cell, new() { Name = title, Exact = true })).ToHaveCountAsync(0);
    }

    // a rating picked on My Log is still there after the page is reloaded
    [Test]
    public async Task Rating_IsSavedAfterReload()
    {
        await SearchForDjango();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Watched", Exact = true }).First.ClickAsync();
        await Page.GetByRole(AriaRole.Link, new() { Name = "My Log" }).ClickAsync();

        await Page.GetByRole(AriaRole.Combobox).SelectOptionAsync("4");
        await Page.ReloadAsync();

        await Expect(Page.GetByRole(AriaRole.Combobox)).ToHaveValueAsync("4");
    }
}