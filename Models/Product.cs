using System;
using System.Collections.Generic;

namespace Homework3_scafolding_.Models;

public partial class Product
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public int? Price { get; set; }

    public int? IdCategory { get; set; }

    public int? Quantity { get; set; }

    public int? IdProducer { get; set; }

    public int? IdMarkup { get; set; }

    public int? IdMearsument { get; set; }

    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    public virtual Category? IdCategoryNavigation { get; set; }

    public virtual Markup? IdMarkupNavigation { get; set; }

    public virtual Measurement? IdMearsumentNavigation { get; set; }

    public virtual Producer? IdProducerNavigation { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
