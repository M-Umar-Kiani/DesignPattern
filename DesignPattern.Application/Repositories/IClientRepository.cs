using DesignPattern.Application.DTOs;
using DesignPattern.Common.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.Application.Repositories
{
    public interface IClientRepository
    {
        Task<AddResponse> AddClientAsync(ClientDto clientDto);
        Task<IEnumerable<GetAllClient>> GetAllClientsAsync();
    }
}
