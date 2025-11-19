using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio2
{
    public abstract class Animal
    {
        public string Nome { get; set; }

        protected Animal(string nome)
        {
            Nome = nome;
        }

        public abstract void FazerSom();

        public void Dormir()
        {
            Console.WriteLine($"{this.Nome} está dormindo...");
        }
    }
}
