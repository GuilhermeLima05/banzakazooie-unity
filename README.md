# BanzaKazooie

Jogo de plataforma 2D desenvolvido em **Unity** com scripts em **C#** para a disciplina de **Game Development**.

## 🎮 Sobre o Jogo
Em **BanzaKazooie**, o jogador atravessa 3 fases com dificuldade crescente, enfrentando inimigos patrulheiros, obstáculos, zonas de queda (água) e coletando moedas e diamantes até alcançar a porta final.

## 🧩 Mecânicas Implementadas
- **Movimentação completa:** andar, correr, pular e escalar.
- **Progressão de níveis:** 3 fases sequenciais (`Level_01`, `Level_02` e `Level_03`) com tela de vitória ao zerar.
- **Inimigos e combate:** patrulha automática com derrota ao pular em cima ou dano ao colidir lateralmente.
- **Checkpoints e Respawn:** retorno ao ponto inicial antes do checkpoint ou ao checkpoint ativado (com restauração de vidas).
- **HUD e Feedback:** pontuação, vidas, indicação da fase atual, painel de Game Over e painel de Vitória.
- **Áudio:** trilha sonora de fundo e efeitos sonoros (pulo, coleta, dano, inimigo derrotado, checkpoint, vitória e game over).

## 🕹️ Controles
| Ação | Tecla |
| :--- | :--- |
| Mover (Esquerda / Direita) | `A` / `D` ou `←` / `→` |
| Correr | `Shift` (Esquerdo ou Direito) |
| Pular | `Espaço` |
| Escalar (Subir / Descer) | `W` / `S` ou `↑` / `↓` |

## 📁 Estrutura do Projeto
- `Assets/_Project/Scripts/` — Códigos-fonte em C# (`PlayerMovement`, `GameManager`, `AudioManager`, `HUDManager`, `EnemyPatrol`, `Collectible`, `Checkpoint`, `KillZone`, `LevelFinish`).
- `Assets/_Project/Scenes/` — Cenas das fases (`Level_01`, `Level_02` e `Level_03`).
- `Assets/_Project/Audio/` — Trilha sonora e efeitos sonoros.
- `Assets/_Project/Animations/` — Animações dos personagens.
- `Screenshots/` — Prints das telas e níveis.

## ▶️ Como Executar
- **Executável:** baixe o `.zip` da build, extraia a pasta completa e execute `Plataforma 2D.exe`.
- **Unity Editor:** abra a pasta do projeto pelo Unity Hub (Unity 6) e dê Play a partir da cena `Assets/_Project/Scenes/Level_01.unity`.

## 🎨 Créditos de Assets
- Sprites/tilesets gratuitos (ex.: Kenney Pixel Platformer).