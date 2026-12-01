using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class Услуги
{
    public int IdUsl { get; set; }

    public string Название { get; set; } = null!;

    public virtual ICollection<Предложения> Предложенияs { get; set; } = new List<Предложения>();
}
