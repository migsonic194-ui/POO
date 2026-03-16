using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class pessoafisica
    {
        public String name;
        public int idade;
        public String cpf;

        public void listardados(String nome, int idade, String cpf)
        {
            Console.WriteLine("nome: " + nome);
            Console.WriteLine("idade: " + idade);
            Console.WriteLine("cpf: " + cpf); }

        }
    }
