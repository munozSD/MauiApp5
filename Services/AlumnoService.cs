using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MauiApp5.Models;
namespace MauiApp5.Services;

public class AlumnoService : IAlumnoService
{
    private List<Alumno> _alumnos = new()
    {
        new Alumno { Id = 1, Nombre = "Juan Pérez", Email = "juan@email.com", Edad = 20 },
        new Alumno { Id = 2, Nombre = "María García", Email = "maria@email.com", Edad = 22 },
        new Alumno { Id = 3, Nombre = "Carlos López", Email = "carlos@email.com", Edad = 19 }
    };

    public List<Alumno> ObtenerTodos() => _alumnos;
    
    public Alumno ObtenerPorId(int id) => _alumnos.FirstOrDefault(a => a.Id == id);
    
    public void Agregar(Alumno alumno)
    {
        alumno.Id = _alumnos.Max(a => a.Id) + 1;
        _alumnos.Add(alumno);
    }
    
    public void Actualizar(Alumno alumno)
    {
        var existente = ObtenerPorId(alumno.Id);
        if (existente != null)
        {
            existente.Nombre = alumno.Nombre;
            existente.Email = alumno.Email;
            existente.Edad = alumno.Edad;
        }
    }
    
    public void Eliminar(int id)
    {
        var alumno = ObtenerPorId(id);
        if (alumno != null)
            _alumnos.Remove(alumno);
    }
}