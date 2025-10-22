using SistemaIgualdadeSalarial.Models;
using SistemaIgualdadeSalarial.Services;
using System;
using System.Collections.Generic;

namespace SistemaIgualdadeSalarial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== SISTEMA IGUALDADE SALARIAL ===");
            Console.WriteLine("Baseado no Art. 461 da CLT e Lei 14.611/2023\n");

            var funcionarios = new List<Funcionario>();

            Console.Write("Quantos funcionários deseja cadastrar? ");
            int quantidade = int.Parse(Console.ReadLine());

            for (int i = 0; i < quantidade; i++)
            {
                Console.WriteLine($"\n--- Funcionário {i + 1} ---");

                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("Cargo: ");
                string cargo = Console.ReadLine();

                Console.Write("Gênero (Masculino/Feminino): ");
                string genero = Console.ReadLine();

                Console.Write("Salário (R$): ");
                double salario = double.Parse(Console.ReadLine());

                Console.Write("Produtividade (0 a 10): ");
                double produtividade = double.Parse(Console.ReadLine());

                Console.Write("Tempo de empresa (anos): ");
                int tempoEmpresa = int.Parse(Console.ReadLine());

                Console.Write("Tempo na função (anos): ");
                int tempoFuncao = int.Parse(Console.ReadLine());

                funcionarios.Add(new Funcionario(nome, cargo, genero, salario, produtividade, tempoEmpresa, tempoFuncao));
            }

            Console.WriteLine("\n=== INICIANDO ANÁLISE ===\n");

            var analiseService = new AnaliseSalarialService();
            analiseService.Analisar(funcionarios);

            Console.WriteLine("\nAnálise concluída. Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
