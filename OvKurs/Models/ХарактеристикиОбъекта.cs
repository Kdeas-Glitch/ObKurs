using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class ХарактеристикиОбъекта
{
    public int IdObjHar { get; set; }

    public int IdObj { get; set; }

    public int IdHar { get; set; }

    public virtual Характеристика IdHarNavigation { get; set; } = null!;

    public virtual Объекты IdObjNavigation { get; set; } = null!;
}
