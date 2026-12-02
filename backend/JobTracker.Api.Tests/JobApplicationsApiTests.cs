using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using JobTracker.Api.Models;
using Xunit;

namespace JobTracker.Api.Tests;

public class JobApplicationsApiTests : IDisposable
{
    private const string Url = "/api/JobApplications";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public JobApplicationsApiTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private async Task<JobApplication> CrearCandidatura(string empresa = "Acme")
    {
        var respuesta = await _client.PostAsJsonAsync(Url, new
        {
            company = empresa,
            position = "Desarrollador Frontend",
            status = "Applied",
            appliedDate = "2026-11-17",
            notes = "Prueba"
        });
        respuesta.EnsureSuccessStatusCode();
        return (await respuesta.Content.ReadFromJsonAsync<JobApplication>(Json))!;
    }

    [Fact]
    public async Task ListarCandidaturas_SinDatos_DevuelveListaVacia()
    {
        var lista = await _client.GetFromJsonAsync<List<JobApplication>>(Url, Json);

        Assert.NotNull(lista);
        Assert.Empty(lista);
    }

    [Fact]
    public async Task CrearCandidatura_DevuelveCreadaConId()
    {
        var creada = await CrearCandidatura("Nova Tech");

        Assert.True(creada.Id > 0);
        Assert.Equal("Nova Tech", creada.Company);
        Assert.Equal(ApplicationStatus.Applied, creada.Status);
    }

    [Fact]
    public async Task CrearCandidatura_SinEmpresa_DevuelveBadRequest()
    {
        var respuesta = await _client.PostAsJsonAsync(Url, new { position = "Desarrollador" });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task ObtenerCandidatura_ConIdInexistente_DevuelveNotFound()
    {
        var respuesta = await _client.GetAsync($"{Url}/9999");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
    }

    [Fact]
    public async Task ActualizarCandidatura_CambiaElEstado()
    {
        var creada = await CrearCandidatura();
        creada.Status = ApplicationStatus.Interview;

        var respuesta = await _client.PutAsJsonAsync($"{Url}/{creada.Id}", creada, Json);
        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);

        var leida = await _client.GetFromJsonAsync<JobApplication>($"{Url}/{creada.Id}", Json);
        Assert.Equal(ApplicationStatus.Interview, leida!.Status);
    }

    [Fact]
    public async Task BorrarCandidatura_LaEliminaDeLaLista()
    {
        var creada = await CrearCandidatura();

        var respuesta = await _client.DeleteAsync($"{Url}/{creada.Id}");
        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);

        var buscada = await _client.GetAsync($"{Url}/{creada.Id}");
        Assert.Equal(HttpStatusCode.NotFound, buscada.StatusCode);
    }
}