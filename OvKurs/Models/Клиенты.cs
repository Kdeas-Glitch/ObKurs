using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class Клиенты
{
    public int IdClient { get; set; }

    public string Фио { get; set; } = null!;

    public string? Телефон { get; set; }

    public string? ПаспортныеДанные { get; set; }

    public virtual ICollection<Контракты> Контрактыs { get; set; } = new List<Контракты>();

    public virtual ICollection<Объекты> Объектыs { get; set; } = new List<Объекты>();
}
