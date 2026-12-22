using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class Риелторы
{
    public int IdRiel { get; set; }

    public int IdComp { get; set; }

    public string Фио { get; set; } = null!;

    public int ПроцентнаяСтавка { get; set; }

    public virtual Компании IdCompNavigation { get; set; } = null!;

    public virtual ICollection<Предложения> Предложенияs { get; set; } = new List<Предложения>();

    public virtual ICollection<ВидыОбъектов> IdTypeObjs { get; set; } = new List<ВидыОбъектов>();
}
