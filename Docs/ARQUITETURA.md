# Arquitetura do SpaceDefender

## Fluxo da campanha

`MainMenu → Level01 → Level02 → Level03 → vitória`

`MissionMenu` liga os botões do menu principal e das telas auxiliares. O `InputSystemUIInputModule` usa as ações persistentes de `Assets/SpaceDefender/Input/Interface.asset` para cliques e navegação por setas e Enter. `LevelSession` controla vidas, placar e células. Ao atravessar uma porta, `MissionProgress` salva a próxima fase e transfere as vidas e o placar para a entrada dessa fase. Somente `Level03` encerra a campanha com vitória.

`MissionProgress` grava em `PlayerPrefs` as fases desbloqueadas, a fase atual, as vidas e os placares de entrada. A perda de uma vida salva as vidas restantes. O respawn conserva as células e o placar da tentativa. Continuar ou reiniciar recarrega a cena e restaura o placar da entrada para evitar a duplicação dos pontos. O reinício repõe três vidas. Uma nova missão começa com zero pontos e conserva o desbloqueio das fases.

## Física e controles

`Astronaut` lê as teclas pelo Input System em `Update` e aplica velocidade em `FixedUpdate`. Uma sonda abaixo da cápsula identifica o chão na camada `StationGround`. A tolerância de borda é de 0,09 s. A janela de entrada do pulo é de 0,12 s, suficiente para conservar um comando dado logo antes do pouso. Dentro do gatilho da escada, a gravidade fica suspensa. Pular desarma a escalada até soltar o eixo vertical ou sair do gatilho.

`PatrolRobot` movimenta o Rigidbody2D cinemático entre dois limites. Ao tocar o robô, `Astronaut.IsStomping` verifica a descida, a posição anterior dos pés e o alinhamento horizontal. O pisão desliga o gatilho do robô, aciona o clipe `Robo_Derrota` e pede à sessão a pontuação de 200, o som e o impulso vertical. Contato lateral causa um dano. Após o respawn, `LevelSession` bloqueia novos danos de contato por 1,15 s. `DamageZone` e `EnergyCell` usam gatilhos para os perigos fixos e para a coleta. `StationCamera` acompanha o astronauta no eixo horizontal e limita a vista às bordas do setor.

## Apresentação

O HUD recebe contadores da sessão. As telas de resultado oferecem **Reiniciar** e **Menu inicial**, além dos atalhos R e M. Esc abre `StationPauseMenu`, que congela o relógio da física e pausa o áudio enquanto a interface continua responsiva. `StationSettingsMenu` compartilha os ajustes nos dois menus e salva volume geral, resolução e tela cheia.

`StationAudio` mantém uma fonte para a trilha em repetição e outra para efeitos curtos. Cada coleta emite um brilho que cresce e desaparece. O trajeto do robô usa um clipe com quadros diferentes da esteira.

## Arte definitiva e alinhamento físico

Os PNGs estão organizados em `Assets/SpaceDefender/Art/Definitiva`, nas pastas `Cenarios`, `Astronauta`, `Robos`, `Objetos` e `Interface`. Os originais permanecem fora do projeto. O utilitário `Tools/preparar_sprites.py` recria os recortes a partir das duas folhas fornecidas, com Pillow, NumPy e SciPy.

O `StationVisualProfile.asset` associa os sprites aos prefabs durante **Setup Game**. Os quadros do astronauta usam uma tela transparente de 256 × 256, pivô central e 100 pixels por unidade. O pé em repouso é ancorado na base do colisor. O patrulheiro humanoide e o robô-aranha recebem a mesma área de dano já usada na campanha. Clipes individuais preservam os estados do Animator e leem quadros distintos para as ações. Pode-se usar um Animator Override Controller no perfil para trocar os clipes.

Cada plataforma é montada nos limites exatos do segmento físico definido em `StationSector.cs`. A imagem de cada escada ocupa a mesma altura e largura do gatilho. Os fundos em paralaxe são paredes decorativas sem componentes de colisão. As luzes de ambiente, as partículas em profundidade e os halos de coleta são visuais.

O menu, o HUD e as telas de resultado usam TextMeshProUGUI em Canvas Screen Space Overlay de referência 1920 × 1080. O modo Expand do Canvas Scaler conserva a área de projeto ao mudar a proporção da janela. `StationTypography` gera o atlas estático Inter SDF de 2048 × 2048, com amostragem de 144 pontos, filtragem bilinear e os caracteres em português. O material usa o shader Distance Field de desktop do TextMeshPro. Os avisos usam um contorno SDF para manter contraste sobre o cenário. A fonte, a licença e os materiais ficam em `Assets/SpaceDefender/Art/Tipografia`.

A UI é composta diretamente na área cliente. A câmera do cenário fica sem alvo de textura e o URP do projeto usa Render Scale 1. Em tela cheia sem bordas, o backbuffer acompanha a resolução atual do monitor para evitar o reescalonamento do quadro inteiro. A resolução escolhida nas configurações vale para o modo janela.

A validação verifica o atlas, o shader, o modo Overlay e os glifos de cada tela. O Editor captura o Game View sem alterar a câmera nem a composição da interface. O executável Windows pode ser conferido com capturas da área cliente, sem redimensionar os PNGs.

## Testar e modificar

`Assets/Editor/StationSector.cs` concentra largura, pontos de escadas, plataformas, perigos, células, rotas dos robôs e próximos setores. As placas metálicas são renderizadores individuais sobre um colisor por trecho. Para alterar a dificuldade, ajuste as distâncias, áreas de pouso ou velocidades no layout e rode o gerador.

A validação usa dispositivos virtuais do Input System no Play Mode. Os casos isolados posicionam o astronauta perto de elementos específicos para verificar dano, proteção, portas bloqueadas, clipes e saltos. Em seguida, `StationContinuousRoute` inicia no menu e avança pelas três cenas usando somente teclas. Ela confere o placar de cada pisão, observa a animação de derrota e verifica coleta, transições e vitória. Consulte `Logs/Auditoria/jogabilidade.txt` para a execução completa.
