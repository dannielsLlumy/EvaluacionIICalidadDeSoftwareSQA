using RandomUserResponse.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace RandomUserResponse.Services
{
    public class RandomUserService : IRandomUserService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://randomuser.me/api/";

        public RandomUserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PaginationViewModel<UserViewModel>> GetUsersAsync(int page = 1, int pageSize = 10)
        {
            // Construir URL correctamente
            var url = $"{ApiUrl}?page={page}&results={pageSize}&seed=abc";

            // Llamar a la API
            var resp = await _httpClient.GetAsync(url);
            resp.EnsureSuccessStatusCode();

            // Leer JSON
            var json = await resp.Content.ReadAsStringAsync();

            // DEBUG: imprimir JSON en consola
            Console.WriteLine($"JSON recibido:\n{json}");

            // Deserializar JSON
            var parsed = JsonSerializer.Deserialize<RandomUserResponse.Models.RandomUserResponse>(json);

            if (parsed?.results == null || !parsed.results.Any())
            {
                Console.WriteLine("No se recibieron usuarios desde la API.");
                return new PaginationViewModel<UserViewModel>
                {
                    Items = new List<UserViewModel>(),
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = 0
                };
            }

            // Transformar a UserViewModel
            var items = parsed.results.Select(r => new UserViewModel
            {
                Id = r.login?.uuid ?? Guid.NewGuid().ToString(),
                FullName = $"{r.name?.first} {r.name?.last}",
                Email = r.email,
                Phone = r.phone,
                Country = r.location?.country,
                Thumbnail = r.picture?.thumbnail,
                MediumImage = r.picture?.medium,
                LargeImage = r.picture?.large
            }).ToList();

            // DEBUG: imprimir usuarios
            foreach (var u in items)
            {
                Console.WriteLine($"Usuario: {u.Id} - {u.FullName} - {u.Email}");
            }

            return new PaginationViewModel<UserViewModel>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = pageSize * 5 // Ajustable según la API
            };
        }

        public async Task<UserViewModel?> GetUserByIdAsync(string id, int page = 1, int pageSize = 10)
        {
            var pageVm = await GetUsersAsync(page, pageSize);
            return pageVm.Items.FirstOrDefault(u => u.Id == id);
        }
    }
}
