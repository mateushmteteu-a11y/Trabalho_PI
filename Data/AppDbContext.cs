using CrudEF.Models;
using Microsoft.EntityFrameworkCore;

optionsBuilder.UseSqlServer(
    @"Server=localhost;
    Database=Sistema_de_Trocas;
    User = root;
    Password=Senac2026;"
)