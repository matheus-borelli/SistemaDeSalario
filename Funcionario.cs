namespace SistemaIgualdadeSalarial.Models
{
    public class Funcionario
    {
        public string Nome { get; set; }
        public string Cargo { get; set; }
        public string Genero { get; set; }
        public double Salario { get; set; }
        public double Produtividade { get; set; }
        public int TempoEmpresa { get; set; }
        public int TempoFuncao { get; set; }

        public Funcionario(string nome, string cargo, string genero, double salario, double produtividade, int tempoEmpresa, int tempoFuncao)
        {
            Nome = nome;
            Cargo = cargo;
            Genero = genero;
            Salario = salario;
            Produtividade = produtividade;
            TempoEmpresa = tempoEmpresa;
            TempoFuncao = tempoFuncao;
        }
    }
}
