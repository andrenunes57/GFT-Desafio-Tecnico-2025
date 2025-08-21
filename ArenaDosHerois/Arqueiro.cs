using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArenaDosHerois
{
    public class Arqueiro : Heroi
    {
        public Arqueiro() : base("Arqueiro", 75) 
        { 
        }

        public override void Atacar()
        {
            Console.WriteLine($"{Nome}: Dispara flechas!");
        }
    }
}
