using System;
using System.Collections.Generic;

namespace demo26.Models;

public partial class ResidentialComplex
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int BuildingCost { get; set; }

    public int ComplexValueAdded { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<House> Houses { get; set; } = new List<House>();
}
