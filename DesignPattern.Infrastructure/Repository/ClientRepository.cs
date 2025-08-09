using DesignPattern.Application.DTOs;
using DesignPattern.Application.Repositories;
using DesignPattern.Common.Response;
using DesignPattern.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPattern.Infrastructure.Repository
{
    public class ClientRepository : IClientRepository
    {
        private DesignPatternsDbContext context;

        public ClientRepository(DesignPatternsDbContext context)
        {
            this.context = context;
        }

        public async Task<AddResponse> AddClientAsync(ClientDto clientDto)
        {
            this.context.Clients.Add(new Infrastructure.Persistence.Entities.Client
            {
                FirstName = clientDto.FirstName,
                LastName = clientDto.LastName,
                Email = clientDto.Email,
                Phone = clientDto.Phone,
                IsActuve = true,
                IsDeleted = false,
                CreatedDate = DateTime.Now
            });
            await this.context.SaveChangesAsync();
            return new AddResponse
            {
                Status= true,
                Message = "Client added successfully"
            };
        }

        public async Task<IEnumerable<GetAllClient>> GetAllClientsAsync()
        {
           var data = await this.context.Clients
                .Where(x => !x.IsDeleted)
                .Select(x => new GetAllClient
                {
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email,
                    Phone = x.Phone,
                    IsActive = x.IsActuve,
                    IsDeleted = x.IsDeleted,
                    CreatedDate =x.CreatedDate
                }).ToListAsync();

            return data;
        }
    }
}
