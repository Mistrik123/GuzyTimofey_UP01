using System;
using System.Collections.Generic;

namespace up01.Models;

public partial class Zakaz
{
    public int Id { get; set; }

    public DateTime DateAndTimeStart { get; set; }

    public int ClientId { get; set; }

    public int StatusId { get; set; }

    public decimal Sum { get; set; }

    public virtual User Client { get; set; } = null!;

    public virtual ICollection<SostavZakaz> SostavZakazs { get; set; } = new List<SostavZakaz>();

    public virtual Status Status { get; set; } = null!;
}
