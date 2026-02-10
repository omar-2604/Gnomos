using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gnomos
{
    public class GnomoLadron : Gnomo
    {
        private string especialidad;
        public bool robarObjeto(Objeto objeto)
        {   
            bool robado = false;
            if (objeto != null)
            {
               robado=true;
            }
           return robado;
        }
    }
}
