using Example.Shared.Services;
using System.Net.Http.Json;

namespace Example.Client;



public class ClientBase<TModel> : IServiceBase<TModel> where TModel : class, new()
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:7056/") };

    public async Task<List<TModel>> GetAllAsync()
    {
        var result = await _http.GetFromJsonAsync<List<TModel>>($"api/{typeof(TModel).Name}/GetAll");
        return result ?? new List<TModel>();
    }



    public async Task<TModel> AddAsync(TModel entity)
    {
        var url = $"api/{typeof(TModel).Name}/{nameof(AddAsync)}";
        var response = await _http.PostAsJsonAsync(url, entity);

        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<TModel>() ?? new TModel();

        var body = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(
            $"Error adding {typeof(TModel).Name}: {(int)response.StatusCode} {response.ReasonPhrase}. Body: {body}");
    }


    public async Task<TModel> DeleteAsync(TModel entity)
    {
        var response = await _http.PostAsJsonAsync($"api/{typeof(TModel).Name}/{nameof(DeleteAsync)}", entity);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<TModel>() ?? new TModel();
        }
        else
        {
            throw new HttpRequestException($"Error adding {typeof(TModel).Name}: {response.ReasonPhrase}");
        }
    }


    public async Task<TModel> GetAsync(int id)
    {
        var response = await _http.PostAsJsonAsync($"api/{typeof(TModel).Name}/{GetAsync}", id);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<TModel>() ?? new TModel();
        }
        else
        {
            throw new HttpRequestException($"Error adding {typeof(TModel).Name}: {response.ReasonPhrase}");
        }
    }

    public async Task<TModel> UpdateAsync(TModel entity)
    {
        var response = await _http.PostAsJsonAsync($"api/{typeof(TModel).Name}/{UpdateAsync}", entity);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<TModel>() ?? new TModel();
        }
        else
        {
            throw new HttpRequestException($"Error adding {typeof(TModel).Name}: {response.ReasonPhrase}");
        }
    }


}
