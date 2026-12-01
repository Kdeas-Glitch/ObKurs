using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class Характеристика
{
    public int IdHar { get; set; }

    public string Type { get; set; } = null!;

    public virtual ICollection<ХарактеристикиОбъекта> ХарактеристикиОбъектаs { get; set; } = new List<ХарактеристикиОбъекта>();
}
