using System;
using System.Collections.Generic;

namespace DesignPattern.Infrastructure.Persistence.Entities;

public partial class Client
{
    public long ClientId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public bool IsActuve { get; set; }

    public DateTime? CreatedDate { get; set; }

    public bool IsDeleted { get; set; }
}
