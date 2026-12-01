using Blazored.LocalStorage;
using MovieLog.Models;

namespace MovieLog.Services
{
    // loads and saves the users film log in the browsers local storage
    public class LogService
    {
        private ILocalStorageService localStorage;
        private string storageKey = "mylog";

        public LogService(ILocalStorageService localStorage)
        {
            this.localStorage = localStorage;
        }

        // all entries or an empty list if nothing has been saved yet
        public async Task<List<LogEntry>> GetAllAsync()
        {
            List<LogEntry>? entries = await localStorage.GetItemAsync<List<LogEntry>>(storageKey);
            return entries ?? new List<LogEntry>();
        }

        // adds a film or changes its status if it already exists
        public async Task AddAsync(MovieSummary movie, LogStatus status)
        {
            List<LogEntry> entries = await GetAllAsync();
            LogEntry? existing = entries.FirstOrDefault(e => e.ImdbID == movie.ImdbID);

            if (existing == null)
            {
                LogEntry entry = new LogEntry();
                entry.ImdbID = movie.ImdbID;
                entry.Title = movie.Title;
                entry.Year = movie.Year;
                entry.Status = status;
                entries.Add(entry);
            }
            else
            {
                existing.Status = status;
            }

            await SaveAsync(entries);
        }

        // saves the whole list
        public async Task SaveAsync(List<LogEntry> entries)
        {
            await localStorage.SetItemAsync(storageKey, entries);
        }
    }
}