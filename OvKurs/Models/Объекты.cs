using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class Объекты
{
    public int IdObj { get; set; }

    public string Адрес { get; set; } = null!;

    public int IdTypeObj { get; set; }

    public double Площадь { get; set; }

    public virtual ВидыОбъектов IdTypeObjNavigation { get; set; } = null!;

    public virtual ICollection<Предложения> Предложенияs { get; set; } = new List<Предложения>();

    public virtual ICollection<ХарактеристикиОбъекта> ХарактеристикиОбъектаs { get; set; } = new List<ХарактеристикиОбъекта>();
}
