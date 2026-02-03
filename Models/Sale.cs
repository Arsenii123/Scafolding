using System;
using System.Collections.Generic;

namespace Homework3_scafolding_.Models;

public partial class Sale
{
    public int Id { get; set; }

    public int? IdProduct { get; set; }

    public int? Price { get; set; }

    public int? Quantity { get; set; }

    public DateOnly? DateOfSale { get; set; }

    public virtual Product? IdProductNavigation { get; set; }
}
