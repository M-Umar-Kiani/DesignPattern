using DesignPattern.Application.DTOs;
using DesignPattern.Application.Services;
using DesignPattern.Common.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DesignPattern.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {

        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }


        [HttpPost]
        public async Task<AddResponse> AddClient([FromBody] ClientDto clientDto)
        {
            var resp = await _clientService.AddClientAsync(clientDto);
            return resp;
        }

        [HttpGet]
        public async Task<IEnumerable<GetAllClient>> GetAllClients()
        {
            var resp = await _clientService.GetAllClientsAsync();
            return resp;
        }
    }
}
