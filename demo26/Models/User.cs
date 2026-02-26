using System;
using System.Collections.Generic;

namespace demo26.Models;

public partial class User
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Email { get; set; }

    public string? Role { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }
}
