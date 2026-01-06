using System;

namespace Volartec.Framework.Common.Util
{
    /// <summary>
    /// Clase que representa a un par nombre / valor, para utilizar en el 
    /// llenado de combos, donde el nombre queda visible mediante el 
    /// método ToString y el valor permanece oculto.
    /// </summary>
    /// <typeparam name="TValue">Tipo de datos del valor</typeparam>
    [Serializable]
    public class NameValuePair<T>
    {
        /// <summary>
        /// Nombre del par
        /// </summary>
        private string _name;

        /// <summary>
        /// Valor del par
        /// </summary>
        private T _value;

        public NameValuePair(String name, T value)
        {
            _name = name;
            _value = value;
        }

        public string Name
        {
            get
            {
                return _name;
            }
        }

        public T Value
        {
            get
            {
                return _value;
            }
        }

        public override string ToString()
        {
            return _name.ToString();
        }

        public override bool Equals(object obj)
        {
            if (obj is NameValuePair<T>)
                return _value.Equals((obj as NameValuePair<T>).Value);
            else
                return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return _name.GetHashCode();
        }
    }
}
