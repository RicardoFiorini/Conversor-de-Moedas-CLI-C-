using System;
using System.Collections.Generic;
using System.Globalization;

// Autor do Projeto: Ricardo Fiorini Cuato

namespace CurrencyConverter
{
    class Program
    {
        // Usamos um Dicionário para armazenar as taxas de câmbio fixas.
        // A chave é o código da moeda (ex: "USD") e o valor é a taxa em relação a uma moeda base (neste caso, USD).
        private static readonly Dictionary<string, decimal> exchangeRates = new Dictionary<string, decimal>
        {
            { "USD", 1.00m },    // Dólar Americano (Moeda Base)
            { "BRL", 5.25m },    // Real Brasileiro
            { "EUR", 0.92m },    // Euro
            { "JPY", 147.50m },  // Iene Japonês
            { "GBP", 0.79m },    // Libra Esterlina
            { "CAD", 1.35m }     // Dólar Canadense
        };

        static void Main(string[] args)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine("    Conversor de Moedas CLI em C#    ");
            Console.WriteLine("=====================================");
            Console.WriteLine("Autor: Ricardo Fiorini Cuato");
            Console.WriteLine();

            while (true)
            {
                PerformConversion();

                Console.Write("\nDeseja realizar outra conversão? (S/N): ");
                string continueResponse = Console.ReadLine() ?? "";
                if (!continueResponse.Trim().ToUpper().Equals("S"))
                {
                    break;
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nObrigado por usar o conversor!");
        }

        private static void PerformConversion()
        {
            // 1. Apresentar as moedas disponíveis
            Console.WriteLine("Moedas disponíveis:");
            foreach (var currency in exchangeRates.Keys)
            {
                Console.Write(currency + " ");
            }
            Console.WriteLine("\n");

            // 2. Obter e validar a moeda de origem
            string sourceCurrency;
            do
            {
                Console.Write("Digite a moeda de ORIGEM (ex: BRL): ");
                sourceCurrency = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (!exchangeRates.ContainsKey(sourceCurrency))
                {
                    Console.WriteLine("Erro: Código de moeda inválido. Tente novamente.");
                }
            } while (!exchangeRates.ContainsKey(sourceCurrency));

            // 3. Obter e validar a moeda de destino
            string targetCurrency;
            do
            {
                Console.Write("Digite a moeda de DESTINO (ex: USD): ");
                targetCurrency = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (!exchangeRates.ContainsKey(targetCurrency))
                {
                    Console.WriteLine("Erro: Código de moeda inválido. Tente novamente.");
                }
            } while (!exchangeRates.ContainsKey(targetCurrency));

            // 4. Obter e validar o valor a ser convertido
            decimal amount;
            while (true)
            {
                Console.Write($"Digite o valor em {sourceCurrency} a ser convertido: ");
                string inputAmount = Console.ReadLine() ?? "";
                
                // Usamos decimal.TryParse para uma validação numérica robusta
                if (decimal.TryParse(inputAmount, NumberStyles.Any, CultureInfo.InvariantCulture, out amount) && amount > 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Erro: Valor inválido. Por favor, insira um número positivo.");
                }
            }

            // 5. Realizar a conversão
            // A lógica é: converter o valor de origem para a moeda base (USD) e depois da base para a moeda de destino.
            decimal amountInBaseCurrency = amount / exchangeRates[sourceCurrency];
            decimal convertedAmount = amountInBaseCurrency * exchangeRates[targetCurrency];

            // 6. Exibir o resultado formatado
            Console.WriteLine("\n--- Resultado ---");
            Console.WriteLine($"{amount:N2} {sourceCurrency} equivalem a {convertedAmount:N2} {targetCurrency}");
            Console.WriteLine("-----------------");
        }
    }
}