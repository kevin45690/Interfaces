using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kevin_Figueroa
{
    public interface IClienteRepositorio
    {
        void agregar(string item);
        bool eliminar(string item);
        List<string> ObtenerTodos();

    }
}
