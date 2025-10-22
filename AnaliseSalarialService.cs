using SistemaIgualdadeSalarial.Models;
using SistemaIgualdadeSalarial.Utils;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaIgualdadeSalarial.Services
{
    public class AnaliseSalarialService
    {
        public void Analisar(List<Funcionario> funcionarios)
        {
            var gruposPorCargo = funcionarios.GroupBy(f => f.Cargo);

            foreach (var grupo in gruposPorCargo)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"\nCargo: {grupo.Key}");
                Console.ResetColor();

                var lista = grupo.ToList();

                for (int i = 0; i < lista.Count; i++)
                {
                    for (int j = i + 1; j < lista.Count; j++)
                    {
                        var f1 = lista[i];
                        var f2 = lista[j];

                        if (ValidadorLegal.FuncoesIguais(f1, f2))
                        {
                            double diferenca = f1.Salario - f2.Salario;

                            if (diferenca == 0)
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"✅ {f1.Nome} e {f2.Nome} estão com salários iguais. (Conforme a lei)");
                                Console.ResetColor();
                            }
                            else if (ValidadorLegal.DeveAlertar(f1, f2))
                            {
                                if (diferenca > 0)
                                {
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine($"⚠ {f1.Nome} ({f1.Genero}) recebe R$ {Math.Abs(diferenca):F2} a mais que {f2.Nome} ({f2.Genero}) — possível desigualdade.");
                                    Console.WriteLine($"   Situação: {f1.Nome} está com vantagem suspeita.");
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                    Console.WriteLine($"⚠ {f2.Nome} ({f2.Genero}) recebe R$ {Math.Abs(diferenca):F2} a mais que {f1.Nome} ({f1.Genero}) — possível desigualdade.");
                                    Console.WriteLine($"   Situação: {f2.Nome} está com vantagem suspeita.");
                                }
                                Console.ResetColor();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Gray;
                                Console.WriteLine($"ℹ {f1.Nome} e {f2.Nome} possuem diferença justificada (mesmo gênero).");
                                Console.ResetColor();
                            }
                        }
                    }
                }
            }
        }
    }
}
