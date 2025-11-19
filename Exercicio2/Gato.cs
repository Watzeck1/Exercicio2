using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio2
{
    public class Gato : Animal
    {
        public Gato(string nome) : base(nome) { }



        public override void FazerSom()
        {
            Console.WriteLine($"{Nome} faz: Miau miau!");
        }
    }
}
