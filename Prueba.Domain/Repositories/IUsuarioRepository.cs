using System.Collections.Generic;
using Prueba.Domain.Entities;

namespace Prueba.Domain.Repositories
{
    public interface IUsuarioRepository
    {
        int Agregar(Usuario usuario);
        bool Modificar(Usuario usuario);
        IReadOnlyList<Usuario> Consultar();
        Usuario ConsultarPorId(int id);
        bool Eliminar(int id);
    }
}
