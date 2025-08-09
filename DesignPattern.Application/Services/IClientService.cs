using DesignPattern.Application.DTOs;
using DesignPattern.Common.Response;
using DesignPattern.Infrastructure.Persistence.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.Application.Services
{
    public interface IClientService 
    {
        Task<AddResponse> AddClientAsync(ClientDto clientDto);
        Task<IEnumerable<GetAllClient>> GetAllClientsAsync();
    }
}
