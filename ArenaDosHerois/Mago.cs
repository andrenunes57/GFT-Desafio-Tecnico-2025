using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArenaDosHerois
{
    public class Mago : Heroi
    {
        public Mago() : base("Mago", 70) 
        {
        }

        public override void Atacar()
        {
            Console.WriteLine($"{Nome}: Lança bola de fogo!");
        }
    }
}
