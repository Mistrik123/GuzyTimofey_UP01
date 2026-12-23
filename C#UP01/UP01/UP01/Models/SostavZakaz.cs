using System;
using System.Collections.Generic;

namespace up01.Models;

public partial class SostavZakaz
{
    public int Id { get; set; }

    public int ZakazId { get; set; }

    public int TovarId { get; set; }

    public int Kolichestvo { get; set; }

    public int RazmerId { get; set; }

    public virtual Razmer Razmer { get; set; } = null!;

    public virtual Tovar Tovar { get; set; } = null!;

    public virtual Zakaz Zakaz { get; set; } = null!;
}
