using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArenaDosHerois
{
    public abstract class Heroi(string nome, int poder)
    {
        public string Nome { get; } = nome;
        public int Poder { get; } = poder;

        public abstract void Atacar();
    }
}
