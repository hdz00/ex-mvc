using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace teste.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokeController:ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PokeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory=httpClientFactory;
        }

        [HttpGet("random")]
        public async Task<IActionResult> GetRandom()
        {
            int id=Random.Shared.Next(1, 1026);

            var client=_httpClientFactory.CreateClient();

            try
            {
                var pokemon=await client.GetFromJsonAsync<PokemonApiResponse>
                (
                    $"https://pokeapi.co/api/v2/pokemon/{id}"
                );

                if (pokemon==null)
                {
                    return NotFound();
                }

                return Ok(new
                {
                    name=pokemon.Name,
                    height=pokemon.Height,
                    weight=pokemon.Weight
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, "Erro ao comunicar com a PokeAPI");
            }
        }

        public class PokemonApiResponse
        {
            [JsonPropertyName("name")]
            public string Name {get; set;}

            [JsonPropertyName("height")]
            public int Height {get; set;}

            [JsonPropertyName("weight")]
            public int Weight {get; set;}
        }
    }
}