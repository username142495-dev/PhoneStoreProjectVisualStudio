using System;
using System.Collections.Generic;

namespace PhoneStoreProjectVisualStudio.Models;

public partial class Review
{
    public int ReviewId { get; set; }

    public int CustomerId { get; set; }

    public int PhoneId { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual Phone Phone { get; set; } = null!;
}
