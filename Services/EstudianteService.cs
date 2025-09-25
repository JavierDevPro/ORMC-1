using orms1.Data;
using orms1.Models;

namespace orms1.Services;

public class EstudianteService
{
    //la coneccion es privada si o si y el _
    private readonly AppDbContext _context;
        
    public EstudianteService(AppDbContext context)
    {
        _context = context;
    }

    public void InsertarEstudiante(int Id,string nombre, int edad, string carrera)
    {
        var estudiante = new Estudiante{idPerson = Id, nombre = nombre, carrera = carrera, edad = edad};
        _context.Estudiantes.Add(estudiante);
        _context.SaveChanges();
    }

    public List<Estudiante> ListarEstudiantes()
    {
        return _context.Estudiantes.ToList();
    }
}