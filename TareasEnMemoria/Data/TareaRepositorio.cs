using TareasEnMemoria.Models;
using System.Collections.Generic;
using System.Linq;

namespace TareasEnMemoria.Data
{
    public static class TareaRepositorio
    {
        private static List<Tarea> tareas = new List<Tarea>();
        private static int contadorId = 1;

        public static List<Tarea> ObtenerTodas() => tareas;

        public static void Agregar(string nombre)
        {
            tareas.Add(new Tarea
            {
                Id = contadorId++,
                Nombre = nombre,
                Completada = false
            });
        }

        public static void Eliminar(int id)
        {
            var tarea = tareas.FirstOrDefault(t => t.Id == id);
            if (tarea != null)
                tareas.Remove(tarea);
        }

        public static void CambiarEstado(int id)
        {
            var tarea = tareas.FirstOrDefault(t => t.Id == id);
            if (tarea != null)
                tarea.Completada = !tarea.Completada;
        }
    }

}