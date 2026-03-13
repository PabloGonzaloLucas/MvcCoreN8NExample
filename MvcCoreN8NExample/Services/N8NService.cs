using MvcCoreN8NExample.Models;
using Newtonsoft.Json;

namespace MvcCoreN8NExample.Services
{
    public class N8NService
    {
        public async Task<Response> Execute(string web)
        {
            string urlHost = "http://localhost:5678/";
            string request = "webhook/probando";
            using (HttpClient client = new HttpClient())
            {
                Data data = new Data
                {
                    PaginaWeb = web,
                };
                var json = JsonConvert.SerializeObject(data);
                client.BaseAddress = new Uri(urlHost);
                var response = await client.PostAsJsonAsync(request, json);
                Response datos = await response.Content.ReadAsAsync<Response>();
                return datos;
            }

        }
    }
}
