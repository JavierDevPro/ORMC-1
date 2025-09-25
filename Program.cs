using orms1.Data;
using orms1.Services;

class Program
{
    static void Main(string[] args)
    {
        var context = new AppDbContext();
        var estudianteService = new EstudianteService(context);
        
        //insert estudiante
        estudianteService.InsertarEstudiante(1,"Jaimito", 24, "Idiomas");
        
        //listar 
        foreach (var est in estudianteService.ListarEstudiantes())
        {
            Console.WriteLine($"El estudiante {est.nombre} es hermoso <3");
        }
    }
}