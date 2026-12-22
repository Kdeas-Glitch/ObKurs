using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class Предложения
{
    public int IdOffer { get; set; }

    public int IdObj { get; set; }

    public int? IdRiel { get; set; }

    public int IdUsl { get; set; }

    public int Цена { get; set; }

    public int Наценка { get; set; }

    public string Описание { get; set; } = null!;

    public bool Статус { get; set; }

    public DateTime ДатаДобавления { get; set; }

    public virtual Объекты IdObjNavigation { get; set; } = null!;

    public virtual Риелторы? IdRielNavigation { get; set; }

    public virtual Услуги IdUslNavigation { get; set; } = null!;

    public virtual ICollection<Контракты> Контрактыs { get; set; } = new List<Контракты>();
}
