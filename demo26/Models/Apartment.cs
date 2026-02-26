using System;
using System.Collections.Generic;

namespace demo26.Models;

public partial class Apartment
{
    public int Id { get; set; }

    public int HouseId { get; set; }

    public string Number { get; set; } = null!;

    public double Area { get; set; }

    public int CountOfRooms { get; set; }

    public int Section { get; set; }

    public int Floor { get; set; }

    public bool IsSold { get; set; }

    public int BuildingCost { get; set; }

    public int ApartmentValueAdded { get; set; }

    public bool IsDeleted { get; set; }

    public virtual House House { get; set; } = null!;
}
