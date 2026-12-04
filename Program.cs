string[] jokenpo = {"Pedra", "Papel", "Tesoura"};
Random sorteador = new Random();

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
        Console.WriteLine("Deu empate!");
    }
    else if ((escolhaJogador == 0 && escolhaPC == 2) ||
             (escolhaJogador == 1 && escolhaPC == 0) ||
             (escolhaJogador == 2 && escolhaPC == 1))
    {
        Console.WriteLine("Você venceu essa rodada!");
    }
    else
    {
        Console.WriteLine("Você perdeu essa rodada!");
    }
}
else
{
    Console.WriteLine("Escolha inválida! Digite 0, 1 ou 2");
}