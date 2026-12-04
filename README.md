# ✊ Jokenpô

*Pedra, papel ou tesoura. Três escolhas, um vencedor. Qual será a sua jogada?*

Projeto desenvolvido em dupla durante a mentoria *Primeiros Commits*.

* [Guilherme Ribeiro](https://github.com/gui-ribcosta)
* [Sávio Castro](https://github.com/Savio-Castro)

Um jogo de Jokenpô desenvolvido em C# para o terminal, criado no contexto da mentoria em grupo *Primeiros Commits*. Escolha sua jogada, desafie o computador e dispute uma partida até conquistar a vitória! 👀

## 🎮 Escolha sua jogada

| Opção | Jogada | Vence de |
|---|---|---|
| 0 | ✊ Pedra | Tesoura |
| 1 | ✋ Papel | Pedra |
| 2 | ✌️ Tesoura | Papel |

A cada rodada, o computador sorteia sua jogada, o jogo compara as escolhas e atualiza o placar. Escolheram a mesma opção? Empate! Nenhum dos dois recebe pontos.

## 🏆 Defina seu desafio

Você decide quantas rodadas serão necessárias para definir o vencedor, desconsiderando os empates.

| Modalidade | Vitórias necessárias |
|---|---|
| Melhor de 3 | 2 |
| Melhor de 5 | 3 |
| Melhor de 7 | 4 |
| Melhor de 9 | 5 |
| Melhor de N | N / 2 + 1 (divisão inteira) |

O jogo aceita qualquer número inteiro positivo e ímpar. A partida termina assim que um dos competidores alcança a quantidade necessária de vitórias.

💡 Digitou uma opção inválida? Nenhuma rodada é contabilizada. O jogo permite que você tente novamente.

## 📊 Além do placar

Ao final de cada partida, o jogo apresenta suas estatísticas:

- Quantidade de vitórias.
- Quantidade de derrotas.
- Quantidade de empates.
- Total de rodadas disputadas.
- Resultado final da partida.

Quer uma revanche? Você pode iniciar uma nova partida sem precisar fechar o programa.

## 🧩 Por trás das jogadas

Sem interfaces gráficas, banco de dados ou bibliotecas externas. Apenas C#, lógica de programação e um terminal.

| Recurso | O que acontece ali |
|---|---|
| Arrays | Armazenam as três jogadas disponíveis. |
| Random | Sorteia a escolha do computador. |
| If / Else | Compara as jogadas e determina o vencedor. |
| While | Controla as rodadas e a escolha da modalidade. |
| Do While | Permite jogar novamente e valida a resposta. |
| TryParse | Valida as entradas sem interromper o programa. |
| Contadores | Registram o placar e as estatísticas da partida. |

O projeto coloca em prática os fundamentos da linguagem C#, trabalhando estruturas condicionais, estruturas de repetição, arrays e validação de dados.

## 🧠 Um detalhe antes de jogar

O computador escolhe suas jogadas aleatoriamente. Não existe uma sequência secreta para descobrir, então confie na sua escolha e conte com um pouco de sorte.

*Agora é com você: pedra, papel ou tesoura?*
