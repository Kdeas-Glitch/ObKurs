using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class Компании
{
    public int IdComp { get; set; }

    public string Название { get; set; } = null!;

    public string ЮрАдресс { get; set; } = null!;

    public virtual ICollection<Риелторы> Риелторыs { get; set; } = new List<Риелторы>();
}
