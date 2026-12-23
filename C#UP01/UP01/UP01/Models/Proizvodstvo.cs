using System;
using System.Collections.Generic;

namespace up01.Models;

public partial class Proizvodstvo
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Tovar> Tovars { get; set; } = new List<Tovar>();
}
