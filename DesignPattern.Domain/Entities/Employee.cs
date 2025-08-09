using System;
using System.Collections.Generic;

namespace DesignPattern.Infrastructure.Persistence.Entities;

public partial class Employee
{
    public long EmployeeId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public bool IsActive { get; set; }

    public DateTime? DateOfBirth { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? CreatedDate { get; set; }
}
