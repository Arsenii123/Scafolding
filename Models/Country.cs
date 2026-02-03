using System;
using System.Collections.Generic;

namespace Homework3_scafolding_.Models;

public partial class Country
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Region> Regions { get; set; } = new List<Region>();
}
