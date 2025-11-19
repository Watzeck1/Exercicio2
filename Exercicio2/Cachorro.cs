using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio2 
{

    
    public class Cachorro : Animal
    {
        public Cachorro(string nome) : base(nome) { }
        

        public override void FazerSom()
        {
            Console.WriteLine($"{Nome} faz: Au au!");
        }
    }
}
