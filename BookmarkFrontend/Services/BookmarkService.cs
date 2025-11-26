using System.Net.Http.Json;
using BookmarkFrontend.Models;

namespace BookmarkFrontend.Services;

public class BookmarkService
{
    private readonly HttpClient _http;

    public BookmarkService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Bookmark>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<Bookmark>>("api/Bookmarks")
               ?? new List<Bookmark>();
    }

    public async Task<Bookmark?> GetByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<Bookmark>($"api/Bookmarks/{id}");
    }

    public async Task CreateAsync(Bookmark bookmark)
    {
        await _http.PostAsJsonAsync("api/Bookmarks", bookmark);
    }

    public async Task UpdateAsync(Bookmark bookmark)
    {
        await _http.PutAsJsonAsync($"api/Bookmarks/{bookmark.Id}", bookmark);
    }

    public async Task DeleteAsync(int id)
    {
        await _http.DeleteAsync($"api/Bookmarks/{id}");
    }
}
