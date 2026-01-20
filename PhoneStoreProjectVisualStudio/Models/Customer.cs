using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStoreProjectVisualStudio.Models;


    [Table("Customers")]
public partial class Customer
{
    [Key]
    [Column("Customer_id")]
    public int CustomerId { get; set; }

    [Column("Customer_Name")]
    public string Name { get; set; } = null!;

    [Column("Customer_Email")]
    public string? Email { get; set; }

    [Column("Customer_PhoneNumber")]
    public string? PhoneNumber { get; set; }

    [Column("Customer_Addres")]
    public string? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    public int Id { get; internal set; }
}
