string[] jokenpo = {"Pedra", "Papel", "Tesoura"};
Random sorteador = new Random();

int jogarNovamente;

do
{
    int vitorias = 0;
    int derrotas = 0;
    int empate = 0;
    int totalRodadas = 0;
    int melhorDe = 5;
    bool modoValido = false;

    while (modoValido == false)
    {
        Console.Write("Melhor de quantas rodadas? ");

        if (int.TryParse(Console.ReadLine(), out melhorDe)
            && melhorDe > 0 && melhorDe % 2 == 1)
        {
            modoValido = true;
        }
        else
        {
            Console.WriteLine("Digite um número positivo e ímpar");
        }
    }

    int vitoriasNecessarias = melhorDe / 2 + 1;

    Console.WriteLine($"\nMelhor de {melhorDe} rodadas escolhido!");
    Console.WriteLine($"Vitórias necessárias: {vitoriasNecessarias}");

    while (vitorias < vitoriasNecessarias && derrotas < vitoriasNecessarias)
    {
        Console.WriteLine();
        Console.WriteLine("============================");
        Console.WriteLine($"Rodada {totalRodadas + 1}");
        Console.WriteLine("============================");
        Console.WriteLine();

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
                    Console.WriteLine("Mas calma, ainda há chances de vencer!");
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

    Console.WriteLine("\n===== E S T A T Í S T I C A S =====");
    Console.WriteLine($"Vitórias: {vitorias}");
    Console.WriteLine($"Derrotas: {derrotas}");
    Console.WriteLine($"Empates: {empate}");
    Console.WriteLine($"Total de Rodadas: {totalRodadas}");

    bool respostaValida = false;

    do
    {
        Console.WriteLine();
        Console.WriteLine("Deseja jogar novamente?");
        Console.WriteLine("1 - Sim | 0 - Não");

        if (int.TryParse(Console.ReadLine(), out jogarNovamente)
            && (jogarNovamente == 1 || jogarNovamente == 0))
        {
            respostaValida = true;
        }
        else
        {
            Console.WriteLine("\nOpção inválida, digite 1 ou 0");
        }

    } while (respostaValida == false);

} while (jogarNovamente == 1);

Console.WriteLine("\nObrigado por jogar! Até a próxima! :)");