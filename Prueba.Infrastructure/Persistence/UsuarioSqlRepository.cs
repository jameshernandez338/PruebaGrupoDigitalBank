using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Prueba.Domain.Entities;
using Prueba.Domain.Repositories;
using Prueba.Infrastructure.Configuration;

namespace Prueba.Infrastructure.Persistence
{
    public class UsuarioSqlRepository : IUsuarioRepository
    {
        private const string Procedimiento = "dbo.sp_Usuario_CRUD";
        private readonly IConnectionStringProvider _connectionStringProvider;

        public UsuarioSqlRepository(IConnectionStringProvider connectionStringProvider)
        {
            _connectionStringProvider = connectionStringProvider ?? throw new ArgumentNullException(nameof(connectionStringProvider));
        }

        public int Agregar(Usuario usuario)
        {
            return Ejecutar('C', cmd => AgregarDatos(cmd, usuario), cmd => Convert.ToInt32(cmd.ExecuteScalar()));
        }

        public bool Modificar(Usuario usuario)
        {
            return Ejecutar('U', cmd => { AgregarId(cmd, usuario.Id); AgregarDatos(cmd, usuario); },
                cmd => Convert.ToInt32(cmd.ExecuteScalar()) > 0);
        }

        public IReadOnlyList<Usuario> Consultar()
        {
            return Ejecutar('R', cmd => { }, Leer);
        }

        public Usuario ConsultarPorId(int id)
        {
            var lista = Ejecutar('R', cmd => AgregarId(cmd, id), Leer);
            return lista.Count > 0 ? lista[0] : null;
        }

        public bool Eliminar(int id)
        {
            return Ejecutar('D', cmd => AgregarId(cmd, id), cmd => Convert.ToInt32(cmd.ExecuteScalar()) > 0);
        }

        private T Ejecutar<T>(char accion, Action<SqlCommand> parametros, Func<SqlCommand, T> ejecucion)
        {
            using (var conexion = new SqlConnection(_connectionStringProvider.GetConnectionString()))
            using (var cmd = new SqlCommand(Procedimiento, conexion) { CommandType = CommandType.StoredProcedure })
            {
                cmd.Parameters.Add("@Accion", SqlDbType.Char, 1).Value = accion.ToString();
                parametros(cmd);
                conexion.Open();
                return ejecucion(cmd);
            }
        }

        private static void AgregarId(SqlCommand cmd, int id)
        {
            cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = id;
        }

        private static void AgregarDatos(SqlCommand cmd, Usuario u)
        {
            cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = u.Nombre;
            cmd.Parameters.Add("@FechaNacimiento", SqlDbType.Date).Value = u.FechaNacimiento.Date;
            cmd.Parameters.Add("@Sexo", SqlDbType.Char, 1).Value = u.Sexo.ToString();
        }

        private static IReadOnlyList<Usuario> Leer(SqlCommand cmd)
        {
            var resultado = new List<Usuario>();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    resultado.Add(new Usuario
                    {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        FechaNacimiento = reader.GetDateTime(2),
                        Sexo = reader.GetString(3)[0]
                    });
                }
            }
            return resultado;
        }
    }
}
