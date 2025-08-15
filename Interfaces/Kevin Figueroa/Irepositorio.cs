using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kevin_Figueroa
{
   public interface Irepositorio<T>
    {
        void Agregar(T item);
        IEnumerable<T> ObtenerTodos();


    }
}
