using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Proyecto2.Entidades;

namespace Proyecto2.Datos
{
    public class UsuarioMantenimientoDAL
    {
        private readonly string _cadenaConexion;

        public UsuarioMantenimientoDAL()
        {
            _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionReparaciones"].ConnectionString;
        }

        public List<Usuario> Listar()
        {
            List<Usuario> lista = new List<Usuario>();

            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Usuarios_Listar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Usuario
                        {
                            UsuarioID = Convert.ToInt32(reader["UsuarioID"]),
                            Nombre = reader["Nombre"].ToString(),
                            CorreoElectronico = reader["CorreoElectronico"].ToString(),
                            Telefono = reader["Telefono"] != DBNull.Value ? reader["Telefono"].ToString() : string.Empty,
                            Activo = Convert.ToBoolean(reader["Activo"]),
                            Rol = reader["Rol"] != DBNull.Value ? reader["Rol"].ToString() : Usuario.RolUsuario
                        });
                    }
                }
            }

            return lista;
        }

        public void Insertar(Usuario usuario, string claveHash)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Usuarios_Insertar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 120).Value = usuario.Nombre;
                cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 150).Value = usuario.CorreoElectronico;
                cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 25).Value =
                    string.IsNullOrWhiteSpace(usuario.Telefono) ? (object)DBNull.Value : usuario.Telefono;
                cmd.Parameters.Add("@ClaveHash", SqlDbType.VarChar, 255).Value = claveHash;
                cmd.Parameters.Add("@Rol", SqlDbType.VarChar, 20).Value = usuario.Rol;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Actualiza los datos del usuario y, si claveHash no es nulo, tambien la clave (en una sola transaccion).
        public void Actualizar(Usuario usuario, string claveHash)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            {
                conn.Open();

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_Usuarios_Actualizar", conn, tran))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuario.UsuarioID;
                            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 120).Value = usuario.Nombre;
                            cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 150).Value = usuario.CorreoElectronico;
                            cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 25).Value =
                                string.IsNullOrWhiteSpace(usuario.Telefono) ? (object)DBNull.Value : usuario.Telefono;
                            cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = usuario.Activo;
                            cmd.Parameters.Add("@Rol", SqlDbType.VarChar, 20).Value = usuario.Rol;
                            cmd.ExecuteNonQuery();
                        }

                        if (!string.IsNullOrEmpty(claveHash))
                        {
                            using (SqlCommand cmd = new SqlCommand("sp_Usuarios_CambiarClave", conn, tran))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;
                                cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuario.UsuarioID;
                                cmd.Parameters.Add("@ClaveHash", SqlDbType.VarChar, 255).Value = claveHash;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
        }

        // Eliminacion real (DELETE). Falla con el error 547 si el usuario tiene equipos asociados.
        public void Eliminar(int usuarioID)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Usuarios_Eliminar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuarioID;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
