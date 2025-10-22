using System;
using System.Collections.Generic;

namespace SistemaIgualdadeSalarial.Services
{
    public class RelatorioService
    {
        public void GerarRelatorio(List<string> alertas)
        {
            Console.WriteLine("\n===== RELATÓRIO DE IGUALDADE SALARIAL =====");

            if (alertas.Count == 0)
            {
                Console.WriteLine("✅ Nenhuma desigualdade salarial encontrada!");
            }
            else
            {
                foreach (var alerta in alertas)
                    Console.WriteLine(alerta);
            }

            Console.WriteLine("============================================");
        }
    }
}
