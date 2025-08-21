using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArenaDosHerois
{
    public class Guerreiro : Heroi
    {
        public Guerreiro() : base("Guerreiro", 80)
        {   
        }

        public override void Atacar()
        {
            Console.WriteLine($"{Nome}: Ataca com espada!");
        }
    }
}
