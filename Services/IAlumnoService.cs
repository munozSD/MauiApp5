using MauiApp5.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp5.Services;

public interface IAlumnoService
{
    List<Alumno> ObtenerTodos();
    Alumno ObtenerPorId(int id);
    void Agregar(Alumno alumno);
    void Actualizar(Alumno alumno);
    void Eliminar(int id);
}