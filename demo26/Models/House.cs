using System;
using System.Collections.Generic;

namespace demo26.Models;

public partial class House
{
    public int Id { get; set; }

    public int ResidentialComplexId { get; set; }

    public string Street { get; set; } = null!;

    public string Number { get; set; } = null!;

    public int BuildingCost { get; set; }

    public int HouseValueAdded { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Apartment> Apartments { get; set; } = new List<Apartment>();

    public virtual ResidentialComplex ResidentialComplex { get; set; } = null!;
}
