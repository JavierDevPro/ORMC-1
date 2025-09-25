using Microsoft.EntityFrameworkCore;
using orms1.Models;

namespace orms1.Data;

public class AppDbContext : DbContext
{
    //aqui en data o infrastructure
    //es donde esta la interaccion con la DB
    //para ello se tiene que heredar : DbContext pero antes se instala
    //la dependencia en terminal
    //>>> dotnet add package Microsoft.EntityFrameworkCore
    //>>> dotnet add package Microsoft.EntityFrameworkCore.Design
    //>>> dotnet add package Pomelo.EntityFrameworkCore.MySql
    // ahora en los 3 puntos le das y buscas NuGet
    // busca que la extencion de Pomelo este ahi
    //luego el ultimo comando:
    //>>> dotnet tool install --global dotnet-ef
    //>>> dotnet ef migrations add InitialCreate <- en este momento salta error aqui.
    public DbSet<Profesor> Profesores { get; set; }
    public DbSet<Estudiante> Estudiantes { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseMySql(
                "server=localhost;" +
                "database=riwi_db;" +
                "user=root;" +
                "password=Riwitactics123*",
                new MySqlServerVersion(new Version(8, 0, 36))
            );
        }
    }
}