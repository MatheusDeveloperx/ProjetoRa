using ProjetoRA.Classes;
using System;

namespace Projeto
{
    class RA
    {
        static void Main()
        {
            string ra = "1";
            do
            {

                List<Aluno> alunos = new List<Aluno>();
                alunos.Add(new Aluno("Otávio Christian", "G9592G8"));
                alunos.Add(new Aluno("Sara Micaelen", "R087840"));
                alunos.Add(new Aluno("Matheus Eduardo", "R0418H9"));
                alunos.Add(new Aluno("Davi Gonçalves", "G9118C6"));
                alunos.Add(new Aluno("Guilherme Falco", "G98HGF3"));
                Console.WriteLine("Bem vindo Aluno(a)!");
                Console.WriteLine("Entre com o RA:");
                Console.WriteLine("Aperte '0' para sair:");
                ra = Console.ReadLine();
                foreach (var aluno in alunos)
                {
                    if (aluno.RA == ra)
                    {
                        Menu(aluno);
                    }
                }
                if (ra != "0" && ra != "G98HGF3" && ra != "G9118C6" && ra != "R0418H9" && ra != "R087840" && ra != "G9592G8")
                {
                    Console.WriteLine("RA INCORRETO!");
                    Console.ReadKey();
                    Console.Clear();
                }
            } while (ra != "0");

            static void Menu(Aluno aluno)
            {
                Console.WriteLine($"Bem vindo {aluno.Name}!");
                Console.WriteLine("Escolha uma das opções!");
                Console.WriteLine("(1) Visualizar informações");
                Console.WriteLine("(2) Retornar ao menu anterior");
                int choice = int.Parse(Console.ReadLine());
                switch (choice)
                {

                    case 1:
                        Console.WriteLine($"{aluno}");
                        break;
                    case 2:
                        Console.WriteLine("Retornando...");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                }
            }
        }
    }
}