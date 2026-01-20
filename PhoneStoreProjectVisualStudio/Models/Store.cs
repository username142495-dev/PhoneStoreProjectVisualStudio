using System;
using System.Collections.Generic;

namespace PhoneStoreProjectVisualStudio.Models;

public partial class Store
{
    public int StoreId { get; set; }

    public string? StoreName { get; set; }

    public string? Location { get; set; }

    public int? PhoneId { get; set; }

    public bool? PhoneStock { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual Phone? Phone { get; set; }

    public virtual ICollection<Storeinventory> Storeinventories { get; set; } = new List<Storeinventory>();
}
