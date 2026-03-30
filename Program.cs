class Program
{
    static void Main()
    {
        Console.WriteLine("=== Entrevista Divertida ===");

        // Pergunta o nome
        Console.Write("Qual é o seu nome? ");
        string nome = Console.ReadLine();

        // Pergunta a idade
        Console.Write("Quantos anos você tem? ");
        int idade = int.Parse(Console.ReadLine());

        // Pergunta a comida favorita
        Console.Write("Qual é a sua comida favorita? ");
        string comida = Console.ReadLine();

        // Pergunta um número
        Console.Write("Digite um número da sorte: ");
        int numero = int.Parse(Console.ReadLine());

        // Faz uma conta com o número da sorte
        int resultado = numero * 3 - idade;

        // Resposta divertida
        Console.WriteLine($"\nPrazer em te conhecer, {nome}!");
        Console.WriteLine($"Você tem {idade} anos e adora {comida}.");
        Console.WriteLine($"Seu número da sorte ({numero}) foi processado pelos meus super algoritmos...");
        Console.WriteLine($"E eu descobri que o resultado misterioso é: {resultado}!");
    }
}