using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LamasAPI.Models;

[Table("llama")]
public partial class Llama
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    public string Name { get; set; } = null!;

    [Column("age")]
    public int? Age { get; set; }

    [Column("color")]
    [StringLength(30)]
    public string? Color { get; set; }

    [Column("weight_kg")]
    public int? WeightKg { get; set; }

    [Column("origin")]
    [StringLength(50)]
    public string? Origin { get; set; }

    [Column("friendly")]
    public bool Friendly { get; set; }
}
