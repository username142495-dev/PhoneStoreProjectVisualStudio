using System;
using System.Collections.Generic;

namespace PhoneStoreProjectVisualStudio.Models;

public partial class Orderdetail
{
    public int OrderDetailId { get; set; }

    public int OrderId { get; set; }

    public int PhoneId { get; set; }

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

    public virtual Order Order { get; set; } = null!;

    public virtual Phone Phone { get; set; } = null!;
}
