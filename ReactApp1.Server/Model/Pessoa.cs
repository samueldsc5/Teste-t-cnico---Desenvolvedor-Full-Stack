using System;

namespace ReactApp1.Server.Model
{
    public class Pessoa
    {
        public int ID;
        public string NOME;
        public int IDADE;

        void avalia_idade()
        {
            if (IDADE > 18)
            {
                Console.WriteLine("idade inválida");
            }
        }
    }
    //regra: se for menor que 18, só despesas devem ser aceitas
}
