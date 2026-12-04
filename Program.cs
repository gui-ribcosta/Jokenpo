string[] jokenpo = {"Pedra", "Papel", "Tesoura"};
Random sorteador = new Random();

int vitorias = 0;
int derrotas = 0;
int empate = 0;
int totalRodadas = 0;
int vitoriasNecessarias = 3;

while (vitorias < vitoriasNecessarias && derrotas < vitoriasNecessarias)
{
    Console.WriteLine("0 - Pedra | 1 - Papel | 2 - Tesoura");
    Console.Write("Sua escolha: ");

    if (int.TryParse(Console.ReadLine(), out int escolhaJogador)
        && escolhaJogador >= 0 && escolhaJogador <= 2)
    {
        string jogadaJogador = jokenpo[escolhaJogador];
        Console.WriteLine($"Você escolheu: {jogadaJogador}");

        int escolhaPC = sorteador.Next(0, 3);
        string jogadaRobo = jokenpo[escolhaPC];
        Console.WriteLine($"O computador escolheu: {jogadaRobo}");

        if (escolhaJogador == escolhaPC)
        {
            empate++;
            Console.WriteLine("\nDeu empate, vamos de novo!!");
        }
        else if ((escolhaJogador == 0 && escolhaPC == 2) ||
                 (escolhaJogador == 1 && escolhaPC == 0) ||
                 (escolhaJogador == 2 && escolhaPC == 1))
        {
            vitorias++;
            Console.WriteLine("\nVocê venceu essa rodada!");

            if (vitorias < vitoriasNecessarias)
            {
                Console.WriteLine($"Faltam {vitoriasNecessarias - vitorias} vitória(s) para vencer a partida!");
            }
        }
        else
        {
            derrotas++;
            Console.WriteLine("\nVocê perdeu essa rodada!");

            if (derrotas < vitoriasNecessarias)
            {
                Console.WriteLine($"Você está a {vitoriasNecessarias - derrotas} derrota(s) de perder a partida!");
            }
        }

        totalRodadas++;
        Console.WriteLine($"\nPlacar: Você {vitorias} x {derrotas} Computador");
    }
    else
    {
        Console.WriteLine("\nEscolha inválida! Digite 0, 1 ou 2");
    }
}

if (vitorias == vitoriasNecessarias)
{
    Console.WriteLine("Você venceu, parabéns!");
}
else
{
    Console.WriteLine("Você perdeu! Mais sorte na próxima vez! :)");
}