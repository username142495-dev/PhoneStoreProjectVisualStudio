using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PhoneStoreProjectVisualStudio.Models;

public partial class Employee
{
    [Key]
    [Column("Emplyee_Id")]
    public int EmployeeId { get; set; }

    [Column("Employee_Name")]
    public string Name { get; set; } = null!;

    [Column("Employee_Position")]
    public string? Position { get; set; }

    [Column("Employee_StoreId")]
    public int StoreId { get; set; }

    public virtual Store Store { get; set; } = null!;
}
