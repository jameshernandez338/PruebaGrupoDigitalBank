using System;

namespace Prueba.Domain.Exceptions
{
    public class ValidacionException : Exception
    {
        public ValidacionException(string mensaje) : base(mensaje) { }
    }
}
