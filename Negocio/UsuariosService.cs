using Microsoft.EntityFrameworkCore;
using Restaurante.Datos;
using Restaurante.Datos.Entidades;

namespace Restaurante.Negocio
{
    public class UsuariosService
    {
        public List<Usuario> Listar()
        {
            using var db = new RestauranteDbContext();
            return db.Usuarios.AsNoTracking()
                .Include(u => u.Rol)
                .OrderBy(u => u.Nombre)
                .ToList();
        }

        public void Crear(string nombre, string nombreUsuario, int rolId)
        {
            using var db = new RestauranteDbContext();
            var usuario = new Usuario();
            AsignarDatos(db, usuario, nombre, nombreUsuario, rolId);
            db.Usuarios.Add(usuario);
            db.SaveChanges();
        }

        public void Actualizar(int id, string nombre, string nombreUsuario, int rolId)
        {
            using var db = new RestauranteDbContext();
            var usuario = db.Usuarios.Find(id)
                ?? throw new InvalidOperationException("El usuario ya no existe.");

            AsignarDatos(db, usuario, nombre, nombreUsuario, rolId);
            db.SaveChanges();
        }

        public void Eliminar(int id)
        {
            using var db = new RestauranteDbContext();
            var usuario = db.Usuarios.Find(id)
                ?? throw new InvalidOperationException("El usuario ya no existe.");

            db.Usuarios.Remove(usuario);
            db.SaveChanges();
        }

        private static void AsignarDatos(RestauranteDbContext db, Usuario usuario,
            string nombre, string nombreUsuario, int rolId)
        {
            nombre = nombre.Trim();
            nombreUsuario = nombreUsuario.Trim();

            if (nombre.Length == 0 || nombreUsuario.Length == 0)
                throw new InvalidOperationException("Completa el nombre y el nombre de usuario.");

            if (!db.Roles.Any(r => r.Id == rolId))
                throw new InvalidOperationException("Selecciona un rol válido.");

            if (db.Usuarios.Any(u =>
                u.NombreUsuario == nombreUsuario && u.Id != usuario.Id))
                throw new InvalidOperationException("Ese nombre de usuario ya existe.");

            usuario.Nombre = nombre;
            usuario.NombreUsuario = nombreUsuario;
            usuario.RolId = rolId;
        }
    }
}
