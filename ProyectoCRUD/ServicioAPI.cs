using System.Net.Http.Json;

public class ServicioAPI
{
    HttpClient cliente = new HttpClient
    {
        BaseAddress = new Uri("https://jsonplaceholder.typicode.com/")
    };

    public async Task<List<Usuario>> GetUsuarios()
    {
        return await cliente.GetFromJsonAsync<List<Usuario>>("users");
    }

    public async Task<HttpResponseMessage> PostUsuario(Usuario u)
    {
        return await cliente.PostAsJsonAsync("users", u);
    }

    public async Task<HttpResponseMessage> PutUsuario(Usuario u)
    {
        return await cliente.PutAsJsonAsync($"users/{u.Id}", u);
    }

    public async Task<HttpResponseMessage> DeleteUsuario(int id)
    {
        return await cliente.DeleteAsync($"users/{id}");
    }
}
