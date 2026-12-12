using System;
using System.Collections.Generic;
using Prueba.Application.Abstractions;
using Prueba.Domain.Entities;
using Prueba.Domain.Exceptions;
using Prueba.Domain.Repositories;

namespace Prueba.Application.Services
{
    public class UsuarioAppService : IUsuarioAppService
    {
        private readonly IUsuarioRepository _repositorio;

        public UsuarioAppService(IUsuarioRepository repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        public int Agregar(Usuario usuario)
        {
            Validar(usuario);
            return _repositorio.Agregar(usuario);
        }

        public void Modificar(Usuario usuario)
        {
            Validar(usuario);
            if (usuario.Id <= 0)
                throw new ValidacionException("El identificador del usuario no es válido.");
            if (!_repositorio.Modificar(usuario))
                throw new ValidacionException("El usuario no existe.");
        }

        public IReadOnlyList<Usuario> Consultar()
        {
            return _repositorio.Consultar();
        }

        public Usuario ConsultarPorId(int id)
        {
            return _repositorio.ConsultarPorId(id);
        }

        public void Eliminar(int id)
        {
            if (!_repositorio.Eliminar(id))
                throw new ValidacionException("El usuario no existe.");
        }

        private static void Validar(Usuario usuario)
        {
            if (usuario == null)
                throw new ValidacionException("El usuario es requerido.");
            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new ValidacionException("El nombre es requerido.");
            if (usuario.Nombre.Length > 100)
                throw new ValidacionException("El nombre no puede superar 100 caracteres.");
            if (usuario.FechaNacimiento.Date > DateTime.Today || usuario.FechaNacimiento.Year < 1753)
                throw new ValidacionException("La fecha de nacimiento no es válida.");
            if (usuario.Sexo != 'M' && usuario.Sexo != 'F')
                throw new ValidacionException("El sexo debe ser M o F.");
        }
    }
}
