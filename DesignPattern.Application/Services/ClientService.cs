using DesignPattern.Application.DTOs;
using DesignPattern.Application.Repositories;
using DesignPattern.Common.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.Application.Services
{
    public class ClientService : IClientService
    {
        private IClientRepository clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            this.clientRepository = clientRepository;
        }

        public Task<AddResponse> AddClientAsync(ClientDto clientDto)
        {
            return this.clientRepository.AddClientAsync(clientDto);
        }

        public Task<IEnumerable<GetAllClient>> GetAllClientsAsync()
        {
            return this.clientRepository.GetAllClientsAsync();
        }
    }
}
