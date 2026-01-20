using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStoreProjectVisualStudio.Models;

public partial class Storeinventory
{
    [Key]
    [Column("Inventory_id")]
    public int InventoryId { get; set; }

    [Column("Storeinventory_StoreId")]
    public int StoreId { get; set; }

    [Column("Storeinventory_PhoneId")]
    public int PhoneId { get; set; }

    public bool? InStock { get; set; }

    public virtual Phone Phone { get; set; } = null!;

    public virtual Store Store { get; set; } = null!;
}
