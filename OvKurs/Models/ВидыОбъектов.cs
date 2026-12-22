using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class ВидыОбъектов
{
    public int IdTypeObj { get; set; }

    public string Название { get; set; } = null!;

    public virtual ICollection<Объекты> Объектыs { get; set; } = new List<Объекты>();

    public virtual ICollection<Риелторы> IdRiels { get; set; } = new List<Риелторы>();
}
