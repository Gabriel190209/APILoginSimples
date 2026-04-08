using System;
using System.Collections.Generic;

namespace APILogin.Models;

public partial class Login
{
    public int Id { get; set; }

    public string Usuario { get; set; } = null!;

    public string Senha { get; set; } = null!;
}
