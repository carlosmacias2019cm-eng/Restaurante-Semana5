using Microsoft.EntityFrameworkCore;
using Restaurante.Datos;
using Restaurante.Datos.Entidades;

namespace Restaurante.Negocio
{
    public class RolesService
    {
        public List<Rol> Listar()
        {
            using var db = new RestauranteDbContext();
            return db.Roles.AsNoTracking().OrderBy(r => r.Nombre).ToList();
        }

        public void Crear(string nombre)
        {
            using var db = new RestauranteDbContext();
            nombre = ValidarNombre(db, nombre);

            db.Roles.Add(new Rol { Nombre = nombre });
            db.SaveChanges();
        }

        public void Actualizar(int id, string nombre)
        {
            using var db = new RestauranteDbContext();
            var rol = db.Roles.Find(id)
                ?? throw new InvalidOperationException("El rol ya no existe.");

            rol.Nombre = ValidarNombre(db, nombre, id);
            db.SaveChanges();
        }

        public void Eliminar(int id)
        {
            using var db = new RestauranteDbContext();
            var rol = db.Roles.Find(id)
                ?? throw new InvalidOperationException("El rol ya no existe.");

            if (db.Usuarios.Any(u => u.RolId == id))
                throw new InvalidOperationException(
                    "No puedes eliminar un rol que tiene usuarios asignados.");

            db.Roles.Remove(rol);
            db.SaveChanges();
        }

        private static string ValidarNombre(
            RestauranteDbContext db, string nombre, int idActual = 0)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new InvalidOperationException("Escribe el nombre del rol.");

            nombre = nombre.Trim();

            if (db.Roles.Any(r => r.Nombre == nombre && r.Id != idActual))
                throw new InvalidOperationException("Ya existe un rol con ese nombre.");

            return nombre;
        }
    }
}
