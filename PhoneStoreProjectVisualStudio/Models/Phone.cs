using System;
using System.Collections.Generic;

namespace PhoneStoreProjectVisualStudio.Models;

public partial class Phone
{
    public int Id { get; set; }

    public string Brand { get; set; } = null!;

    public decimal? Price { get; set; }

    public decimal? Rating { get; set; }

    public string? Description { get; set; }

    public DateOnly? ReleaseDate { get; set; }

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<Storeinventory> Storeinventories { get; set; } = new List<Storeinventory>();

    public virtual ICollection<Store> Stores { get; set; } = new List<Store>();
    public Customer Customer { get; internal set; }
}
