using DAL.DTOs;
using DAL.Exceptions;
using DAL.Models;
using DAL.Validators;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos
{
    public static class UsuarioDato
    {
        private const int IdTipoAdministrador = 1;

        private static async Task ComprobarReferenciasAsync(ClubRecetasCompartidasContext db, int? idPais, int? idTipoUsuario)
        {
            if (idPais is not null)
                await Comprobar.Existe(db.Pais.Select(p => p.IdPais), idPais.Value, "ningún país");
            if (idTipoUsuario is not null)
                await Comprobar.Existe(db.TipoUsuario.Select(t => t.IdTipoUsuario), idTipoUsuario.Value, "ningún tipo de usuario");
        }

        // Impide quedarse sin administradores al borrar o cambiar de tipo a un usuario
        private static async Task ComprobarNoEsUltimoAdminAsync(ClubRecetasCompartidasContext db, Usuario u)
        {
            if (u.FkTipoUsuario == IdTipoAdministrador
                && await db.Usuario.CountAsync(x => x.FkTipoUsuario == IdTipoAdministrador) == 1)
                throw new InvalidOperationException("No se puede quitar el último administrador");
        }

        public static async Task<int> CrearAsync(Usuario u)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                await ComprobarReferenciasAsync(db, u.FkPais, u.FkTipoUsuario);
                if (await db.Usuario.AnyAsync(x => x.NickName == u.NickName))
                    throw new ValorDuplicadoException($"Ya existe un usuario con el NickName '{u.NickName}'");
                db.Usuario.Add(u);
                await db.SaveChangesAsync();
                return u.IdUsuario;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe un usuario con el NickName '{u.NickName}'", ex);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<List<Usuario>> ListarAsync()
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Usuario.ToListAsync();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<Usuario> BuscarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var user = await db.Usuario
                    .SingleOrDefaultAsync(u => u.IdUsuario == id);
                return user ?? throw new InvalidOperationException("Usuario no encontrado");
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<int> ContarRecetasAsync(int idUsuario)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.Receta.CountAsync(r => r.FkUsuario == idUsuario);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        // Borra el usuario, sus favoritos y sus recetas (la BD tiene Receta -> Usuario en cascada).
        public static async Task<bool> BorrarAsync(int id)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var fila = await db.Usuario.SingleOrDefaultAsync(u => u.IdUsuario == id);
                if (fila is null) return false;
                await ComprobarNoEsUltimoAdminAsync(db, fila);

                await using var tx = await db.Database.BeginTransactionAsync();
                var recetas = await db.Receta.Where(r => r.FkUsuario == id).Select(r => r.IdReceta).ToListAsync();
                await RecetaDato.BorrarConDependientesAsync(db, recetas);
                await db.UsuarioFavorito.Where(f => f.FkUsuario == id).ExecuteDeleteAsync();
                await db.Usuario.Where(u => u.IdUsuario == id).ExecuteDeleteAsync();
                await tx.CommitAsync();
                return true;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> ModificarAsync(int id, ModificarUsuarioDto dto)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                var u = await db.Usuario.SingleOrDefaultAsync(x => x.IdUsuario == id);
                if (u is null) return false;

                await ComprobarReferenciasAsync(db, dto.FkPais, dto.FkTipoUsuario);
                if (dto.FkTipoUsuario is not null && dto.FkTipoUsuario != u.FkTipoUsuario)
                    await ComprobarNoEsUltimoAdminAsync(db, u);
                if (dto.NickName is not null
                    && await db.Usuario.AnyAsync(x => x.NickName == dto.NickName && x.IdUsuario != id))
                    throw new ValorDuplicadoException($"Ya existe un usuario con el NickName '{dto.NickName}'");

                if (dto.NickName is not null)        u.NickName = dto.NickName;
                if (dto.Password is not null)        u.Password = dto.Password;
                if (dto.Nombre is not null)          u.Nombre = dto.Nombre;
                if (dto.Apellido is not null)        u.Apellido = dto.Apellido;
                if (dto.Email is not null)           u.Email = dto.Email;
                if (dto.FechaNacimiento is not null) u.FechaNacimiento = dto.FechaNacimiento;
                if (dto.FkPais is not null)          u.FkPais = dto.FkPais.Value;
                if (dto.FkTipoUsuario is not null)   u.FkTipoUsuario = dto.FkTipoUsuario.Value;

                await db.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException($"Ya existe un usuario con el NickName '{dto.NickName}'", ex);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<int> CrearFavoritoAsync(int idUsuario, int idReceta)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();

                await Comprobar.Existe(db.Usuario.Select(u => u.IdUsuario), idUsuario, "ningún usuario");
                await Comprobar.Existe(db.Receta.Select(r => r.IdReceta), idReceta, "ninguna receta");
                if (await db.UsuarioFavorito.AnyAsync(f => f.FkUsuario == idUsuario && f.FkReceta == idReceta))
                    throw new ValorDuplicadoException("Este usuario ya tiene esta receta en favoritos");

                var favorito = new UsuarioFavorito { FkUsuario = idUsuario, FkReceta = idReceta };
                db.UsuarioFavorito.Add(favorito);
                await db.SaveChangesAsync();
                return favorito.IdUsuarioFavorito;
            }
            catch (DbUpdateException ex) when (ValorDuplicadoException.EsClaveDuplicada(ex))
            {
                throw new ValorDuplicadoException("Este usuario ya tiene esta receta en favoritos", ex);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<bool> BorrarFavoritoAsync(int idUsuario, int idReceta)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.UsuarioFavorito
                    .Where(f => f.FkUsuario == idUsuario && f.FkReceta == idReceta)
                    .ExecuteDeleteAsync() > 0;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }

        public static async Task<List<Receta>> ListarFavoritosAsync(int idUsuario)
        {
            try
            {
                await using var db = ConexionEf.CrearContexto();
                return await db.UsuarioFavorito
                    .Where(f => f.FkUsuario == idUsuario)
                    .Select(f => f.FkRecetaNavigation)
                    .ToListAsync();
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.InnerException?.Message);
                throw;
            }
        }
    }
}
