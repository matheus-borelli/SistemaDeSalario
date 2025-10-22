using SistemaIgualdadeSalarial.Models;
using System;

namespace SistemaIgualdadeSalarial.Utils
{
    public static class ValidadorLegal
    {
        public static bool FuncoesIguais(Funcionario f1, Funcionario f2)
        {
            return f1.Cargo.Equals(f2.Cargo, StringComparison.OrdinalIgnoreCase)
                && Math.Abs(f1.Produtividade - f2.Produtividade) <= 1
                && Math.Abs(f1.TempoEmpresa - f2.TempoEmpresa) <= 4
                && Math.Abs(f1.TempoFuncao - f2.TempoFuncao) <= 2;
        }

        public static bool DeveAlertar(Funcionario f1, Funcionario f2)
        {
            return f1.Genero != f2.Genero;
        }
    }
}
