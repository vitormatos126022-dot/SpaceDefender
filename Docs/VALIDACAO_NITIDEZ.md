# Validação de nitidez do SpaceDefender

O AventuraPixel2D foi consultado em modo somente leitura. Seu `PixelUi` usa `GUI.Label` e calcula a escala com as dimensões da tela. A referência técnica foi separar o desenho da interface da amostragem dos sprites do cenário.

No SpaceDefender, o Canvas permanece em Screen Space Overlay, com referência de 1920 × 1080. A captura antiga do Editor ligava o Canvas à câmera e a uma Render Texture. O novo roteiro captura o quadro final sem alterar a câmera ou a composição da interface. Em tela cheia sem bordas, o jogo usa a resolução atual do monitor, evitando ampliar um quadro de resolução menor.

O atlas estático Inter tem 2048 × 2048 texels, amostragem de 144 pontos e filtragem bilinear. Os materiais usam o shader TextMeshPro Distance Field, com um contorno separado para os avisos. O URP mantém Render Scale 1 e as câmeras do jogo ficam sem Render Texture.

## Executável Windows x64

| Resolução do quadro | Janela | Tela cheia sem bordas |
| --- | --- | --- |
| 1280 × 720 | [Menu](Imagens/Renderizacao/1280x720-janela/menu.png) · [HUD](Imagens/Renderizacao/1280x720-janela/hud-estacao.png) | [Menu](Imagens/Renderizacao/1280x720-tela-cheia/menu.png) · [HUD](Imagens/Renderizacao/1280x720-tela-cheia/hud-estacao.png) |
| 1920 × 1080 | [Menu](Imagens/Renderizacao/1920x1080-janela/menu.png) · [HUD](Imagens/Renderizacao/1920x1080-janela/hud-estacao.png) | [Menu](Imagens/Renderizacao/1920x1080-tela-cheia/menu.png) · [HUD](Imagens/Renderizacao/1920x1080-tela-cheia/hud-estacao.png) |

Os PNGs foram capturados diretamente do quadro final do Player, sem redimensionamento. O recorte do título do menu teve 20.468 pixels idênticos de 20.468 em 720p e 46.410 de 46.410 em 1080p ao comparar janela e tela cheia na mesma resolução.

208 verificações passaram no Unity 6000.6.8f1, com 199 na suíte de jogabilidade e 9 na retomada. A run contínua usou os controles do jogo desde o menu até a vitória. A suíte conferiu também a física, a pontuação, a interface e o salvamento após reabrir o Unity. Os relatórios locais gerados pelo roteiro ficam em `Logs/Auditoria`.
