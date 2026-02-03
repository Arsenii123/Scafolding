using System;
using System.Collections.Generic;

namespace Homework3_scafolding_.Models;

public partial class Producer
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? IdAddress { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
