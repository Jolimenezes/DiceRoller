using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DiceRoller.Models
{
     public class Dado
    {
        private int qteLados { get; set; }
        private int ladoSorteado { get; set; }

        public int LadoSorteado { get => ladoSorteado; set => ladoSorteado = value; }

        public Dado(int qteLados) 
        {
            this.qteLados = qteLados;
        }

        public void Rolar() 
        {
            ladoSorteado = (Random.Shared.Next(1, qteLados + 1));
        }
    }
}
