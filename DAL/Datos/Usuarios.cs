using DAL.Models;

namespace DAL.Datos
{
    public class Usuarios
    {
        public async Task<int> CrearUsuarioAsync(Usuario u)
        {
            using var db = ConexionEf.CrearContexto();

            db.Usuario.Add(u);
            await db.SaveChangesAsync();
            return u.IdUsuario;
        }

        public async Task<List<Usuario>> ListarUsuarioAsync()
        {
            using var db = ConexionEf.CrearContexto();

            var filas = db.Usuario.ToList();
            return (filas);
        }
    }
}
