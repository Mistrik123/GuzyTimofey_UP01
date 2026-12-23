using System;
using System.Collections.Generic;

namespace up01.Models;

public partial class Razmer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<PrihodTovar> PrihodTovars { get; set; } = new List<PrihodTovar>();

    public virtual ICollection<SostavZakaz> SostavZakazs { get; set; } = new List<SostavZakaz>();
}
