# Créditos do SpaceDefender

## Imagens geradas pelo ChatGPT

Os cinco arquivos abaixo foram fornecidos para esta edição em WebP. Os originais permanecem na pasta `C:\Projetos\SpaceDefenderArteOriginal`. Os arquivos utilizados pelo Unity ficam em `Assets/SpaceDefender/Art/Definitiva`.

| Arquivo de origem | Uso no jogo |
| --- | --- |
| Estação Espacial Neon Industrial-1.webp | Fundo azul da Estação Espacial e arte do menu. |
| Laboratório Abandonado Neon Verde-2.webp | Fundo verde do Laboratório Abandonado. |
| Núcleo do Reator em Brasa-3.webp | Fundo vermelho e âmbar do Reator Nuclear. |
| Folha de sprites do astronauta sci-fi.webp | Retrato do menu e quadros individuais de repouso, caminhada, corrida, pulo e escalada. |
| Sprite Sheet de Robôs Sci‑Fi em Português.webp | Quadros do patrulheiro e do robô-aranha, plataformas, escada, espinhos, célula e porta. |

As três paredes de fundo foram editadas com a ferramenta integrada de imagens do ChatGPT. As folhas foram segmentadas localmente com máscaras de transparência e exportadas em quadros individuais. A porta aberta é uma derivação da moldura recortada. A integração, a interface, a iluminação de cena e os efeitos em execução foram implementados para o SpaceDefender em Unity e C#.

### Direção das edições dos fundos

O prompt comum pediu uma parede decorativa lateral em 16:9 que preservasse o estilo de quadrinhos, a paleta e o motivo identificável de cada original. Pediu a remoção de plataformas, escadas, passarelas, corrimãos, caixotes e portas jogáveis do primeiro plano. As referências por fase foram as janelas orbitais com planeta e néon ciano, os tanques verdes do laboratório e a coluna luminosa âmbar do reator. A ferramenta usada foi a edição integrada de imagens do ChatGPT, uma vez para cada cenário.

## Áudio e ferramentas

- **Assistência no desenvolvimento** — ChatGPT/Codex auxiliou na implementação, na revisão do código, na automação dos testes e na documentação. A geração e a edição das imagens estão descritas acima.

- **Música e efeitos** — a trilha eletrônica **Órbita** e os efeitos de pulo, coleta, dano, contato com robô, derrota de robô, porta bloqueada e saída foram sintetizados para o jogo. Os WAVs ficam em `Assets/SpaceDefender/Audio`. O gerador local é `Tools/gerar_audio.py`.
- **Tipografia Inter** — The Inter Project Authors. A fonte Inter Regular foi obtida dos recursos de exemplo do pacote Unity Render Pipelines Core e distribuída sob a SIL Open Font License 1.1. A licença acompanha o arquivo original em `Assets/SpaceDefender/Art/Tipografia/Inter-LICENSE.txt`. Os recursos essenciais do TextMeshPro incluem Liberation Sans como fonte de reserva, com a respectiva licença em `Assets/TextMesh Pro/Fonts`.
- **Ferramentas da Unity Technologies** — Unity 6000.6.8f1, Universal Render Pipeline com Renderer 2D, Input System, Unity UI com TextMeshPro e Animator. Consulte `Packages/manifest.json` para as dependências do projeto.
