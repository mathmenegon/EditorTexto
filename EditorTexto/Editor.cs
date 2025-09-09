using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.InteropServices.Marshalling;

namespace EditorTexto
{
    internal class Editor
    {
        public void Start()
        {
            Menu();
        }

        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("Menu de opções");
            Console.WriteLine("1 - Abrir arquivo");
            Console.WriteLine("2 - Criar novo arquivo");
            Console.WriteLine("3 - Apagar arquivo");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("Escolha uma opção: ");
            short opcao = short.Parse(Console.ReadLine()!);

            switch (opcao)
            {
                case 0:
                    System.Environment.Exit(0); break;
                case 1: 
                    Abrir(); break;
                case 2:
                    Criar(); break;
                case 3:
                    Excluir(); break;
                default:
                    Menu(); break;
            }
        }

        static void Abrir()
        {
            Console.Clear();
            Console.WriteLine("Qual o caminho do Arquivo?");
            string caminho = Console.ReadLine()!;

            using (var arquivo = new StreamReader(caminho))
            {
                string texto = arquivo.ReadToEnd();
                Console.WriteLine(texto);
            }

            Console.WriteLine("");
            Console.ReadLine();
            Menu();
        }

        static void Criar()
        {
            Console.Clear();
            Console.WriteLine("Digite seu texto abaixo (ESC para sair)");
            Console.WriteLine("--------------");
            string texto = "";

            do
            {
                texto += Console.ReadLine();
                texto += Environment.NewLine;
            }
            while (Console.ReadKey().Key != ConsoleKey.Escape);

            Salvar(texto);
        }

        static void Salvar(string texto)
        {
            Console.Clear();
            Console.WriteLine("Digite o caminho para salvar o arquivo: ");
            var caminho = Console.ReadLine()!;

            using (var file = new StreamWriter(caminho))
            {
                file.Write(texto);
            }

            Console.WriteLine($"Arquivo {caminho} salvo Com sucesso");
            Console.ReadLine();
            Menu();
        }

        static void Excluir()
        {
            Console.Clear();
            Console.WriteLine("Digite o caminho do arquivo que quer excluir:");
            string caminho = Console.ReadLine()!;

            if (File.Exists(caminho))
            {
                File.Delete(caminho);
            }

            Console.WriteLine($"Arquivo {caminho} deletado com sucesso");
            Console.ReadLine();
            Menu();
        }
    }
}
