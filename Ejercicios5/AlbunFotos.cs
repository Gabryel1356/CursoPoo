using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicios5
{
    public class AlbunFotos
    {
        private int _numPaginas { get; set; }

        

        public AlbunFotos()
        {
            _numPaginas = 16;
        }

        public AlbunFotos(int numPaginas)
        {
            _numPaginas = numPaginas;
        }


        public int GetNumerosPaginas()
        {
          return _numPaginas;
        }   



    }
}
