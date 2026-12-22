using System;
using System.Collections.Generic;

namespace OvKurs.Models;

public partial class Контракты
{
    public int IdCont { get; set; }

    public int IdOffer { get; set; }

    public int IdRiel { get; set; }

    public DateTime ДатаРегистрации { get; set; }

    public DateTime ДатаРасторжения { get; set; }

    public int? IdClient { get; set; }

    public virtual Клиенты? IdClientNavigation { get; set; }

    public virtual Предложения IdOfferNavigation { get; set; } = null!;
}
