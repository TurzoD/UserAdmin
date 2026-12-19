using System;
using System.Collections.Generic;
using System.Text;

namespace UserAdmin.Models
{
    class User
    {
     public int? Id { get; set; }
     public string? UserName { get; set; }
     public string? Email { get; set; }
     public string Password { get; set; } =string.Empty; // string.Empty = string?  egyenértékű a két kifejezéssel
     public DateTime RegisterdAt { get; set; }


    }
}
