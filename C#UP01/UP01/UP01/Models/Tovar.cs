using System;
using System.Collections.Generic;

namespace up01.Models;

public partial class Tovar
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int SubcategoryId { get; set; }

    public decimal Stoimost { get; set; }

    public string Sostav { get; set; } = null!;

    public string Opisanie { get; set; } = null!;

    public int ProizvodstvoId { get; set; }

    public string? Image { get; set; }

    public virtual ICollection<PrihodTovar> PrihodTovars { get; set; } = new List<PrihodTovar>();

    public virtual Proizvodstvo Proizvodstvo { get; set; } = null!;

    public virtual ICollection<SostavZakaz> SostavZakazs { get; set; } = new List<SostavZakaz>();

    public virtual Subcategory Subcategory { get; set; } = null!;
}
