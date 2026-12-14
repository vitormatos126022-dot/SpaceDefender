# SpaceDefender

Victor Mattos · UNIFECAF · Análise e Desenvolvimento de Sistemas · Game Development · 2026

Plataforma lateral 2D em uma estação orbital. A edição Full HD usa cinco imagens geradas pelo ChatGPT como base para os cenários, a interface e os sprites animados. Depois de um apagão, um astronauta atravessa três setores e recupera as células de energia necessárias para estabilizar o reator.

![Menu principal do SpaceDefender com tipografia Full HD](Docs/Imagens/Renderizacao/1920x1080-tela-cheia/menu.png)

## Executar

- **Windows x64** — baixe o [ZIP da Release v1.0.0](https://github.com/vitormatos126022-dot/SpaceDefender/releases/download/v1.0.0/SpaceDefender-Windows-x64.zip). Extraia todo o conteúdo e abra `SpaceDefender.exe`. No projeto local, o ZIP fica em `Entrega/`.
- **Editor** — abra o projeto no Unity **6000.6.8f1** com Universal 2D. Abra `Assets/Scenes/MainMenu.unity` e pressione **Play**. Também é possível abrir uma fase diretamente pelo Editor.

## Tecnologias

Unity 6000.6.8f1, C#, Universal Render Pipeline 2D, Unity Input System, TextMeshPro e Visual Studio Code.

Os menus, o HUD e as telas de resultado usam TextMeshPro com a fonte Inter e Canvas de referência 1920 × 1080. No menu inicial, escolha **Nova missão**, **Continuar missão** ou uma fase desbloqueada. Use as setas e **Enter** ou o mouse. Abra **Como jogar** para consultar os controles e **Configurações** para ajustar o volume geral, a resolução e a tela cheia.

Em janela, o seletor define a resolução da área de jogo. Em tela cheia sem bordas, o jogo usa a resolução atual do monitor e mantém a interface na resolução de apresentação. O ajuste da janela fica salvo para quando voltar a esse modo.

## Controles

| Ação | Teclas |
| --- | --- |
| Andar | A/D ou ←/→ |
| Correr | Shift + direção |
| Pular e sair de uma escada com um salto | Espaço |
| Derrotar um robô | Pule e caia sobre ele |
| Subir/descer na escada | W/S ou ↑/↓ |
| Pausar ou retomar a fase | Esc |
| Reiniciar a fase atual | R ou botão Reiniciar |
| Voltar ao menu inicial | M ou botão Menu inicial |

## Campanha

| Cena | Setor | Células | Desafio |
| --- | --- | --- | --- |
| `Level01` | Estação Espacial | 4 | Visores orbitais, primeira escalada, passarela e vãos curtos |
| `Level02` | Laboratório Abandonado | 5 | Tanques de pesquisa, dois acessos verticais, vãos mais largos e mais patrulhas |
| `Level03` | Reator Nuclear | 6 | Colunas do reator, riscos perto das bordas e as patrulhas mais rápidas |

A campanha começa com três vidas. O contato lateral com um robô tira uma vida e devolve o astronauta ao início do setor com 1,15 s de proteção contra contatos. O respawn preserva os pontos e as células já coletadas. Ao zerar as vidas aparece o **Game Over**. Cair sobre um robô rende 200 pontos e dá um pequeno salto de rebote, com animação e som de derrota. Cada célula vale 100 pontos.

A saída abre quando todas as células da fase foram recuperadas. Ao tocar a porta, o jogo avança automaticamente com as vidas restantes e o placar acumulado. Somente a saída do Reator Nuclear exibe a vitória.

O progresso e as configurações são salvos localmente. **Continuar missão** carrega a entrada da fase atual com o placar registrado e as vidas restantes. As células e os inimigos são recriados. **Reiniciar** também restaura o placar de entrada e sempre repõe as três vidas. **Nova missão** inicia a Estação Espacial com zero pontos e mantém as fases já desbloqueadas na seleção.

## Ferramentas do Editor

- **Tools > SpaceDefender > Setup Game** reconstrói o menu, as três fases e seus prefabs e referências. A reconstrução restaura os layouts definidos em `StationSector.cs`.
- **Tools > SpaceDefender > Validate Campaign** verifica a interface, os casos isolados de jogabilidade e uma partida completa do menu à vitória usando as ações do Input System. O resultado fica em `Logs/Auditoria/jogabilidade.txt`.
- **Tools > SpaceDefender > Build Windows x64** exporta `Entrega/Windows-x64/SpaceDefender.exe`.

## Documentação

[Arquitetura e substituição de arte](Docs/ARQUITETURA.md) · [Créditos e licenças dos recursos](Docs/CREDITOS.md)

## Validação

**208 verificações aprovadas**, com 199 na suíte de jogabilidade e 9 na retomada. A partida contínua foi do menu à vitória com 15 células, 7 robôs derrotados, 3 vidas e 2.900 pontos. O executável foi validado em 720p e 1080p, em janela e tela cheia. [Resultados e capturas do executável](Docs/VALIDACAO_NITIDEZ.md)

## Capturas

[Menu](Docs/Imagens/menu-inicial.png) · [Pausa](Docs/Imagens/pausa.png) · [Configurações](Docs/Imagens/configuracoes.png) · [Créditos no jogo](Docs/Imagens/creditos.png) · [Estação](Docs/Imagens/level01-estacao-espacial.png) · [Laboratório](Docs/Imagens/level02-laboratorio-abandonado.png) · [Reator](Docs/Imagens/level03-reator-nuclear.png) · [Game Over](Docs/Imagens/game-over.png) · [Vitória](Docs/Imagens/campanha-concluida.png)
