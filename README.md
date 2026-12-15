# NP3D: Negócio Protegido

Protótipo 3D do Grupo G8 sobre cibersegurança para pequenas organizações.
Disciplina de Software Educativo, ISCED. Feito em Unity 6 LTS (6000.0.85f2).

![Vista geral do bairro](NP3D_Bairro/Capturas/01_bairro.png)

## Projectos

| Pasta | O que é |
|---|---|
| `NP3D_Bairro` | Bairro low-poly à volta da Rua do Comércio. É o jogo completo. |
| `NP3D_G8` | Primeira cena 3D, entregue no E2. |

## O jogo

O jogador é consultor de segurança na fictícia Rua do Comércio e ajuda seis negócios. Em cada um:

1. **Diagnóstico**: conversa com a pessoa e investiga seis pontos. Decide se cada um é um risco ou se está bem.
2. **Plano**: escolhe medidas com um orçamento em kwanzas fictícios. O dinheiro não chega para tudo.
3. **Dia de imprevistos**: toma quatro decisões e vê o que o plano evitou.
4. **Resultado**: pontos, estrelas e conselhos. Pode repetir com outro plano.

Antes e depois há um questionário opcional de seis perguntas, para comparar o que mudou.

![Interior da farmácia](NP3D_Bairro/Capturas/06_interior_farmacia.png)

| Tecla | O que faz |
|---|---|
| WASD ou setas | Andar (Shift corre) |
| E | Entrar no negócio |
| Q e R, ou arrastar o rato | Rodar a vista |
| Roda do rato | Aproximar e afastar |
| 1, 2, 3 | Escolher uma resposta |
| Enter ou Espaço | Continuar |
| Esc | Pausa, som e qualidade da imagem |

O jogo funciona sem internet. O progresso fica só no computador, com um registo anónimo de pontos (`registo_np3d.csv`, o caminho aparece em "Sobre o projecto"). Não pede nomes, contas nem palavras-passe.

## Abrir no Unity

1. No Unity Hub: **Projectos > Adicionar > Adicionar projecto do disco** e escolher a pasta `NP3D_Bairro`.
2. Abrir a cena `Assets/NP3D/Cenas/Bairro`.
3. Carregar em Play.

Para criar o programa: menu **NP3D > Gerar versão Windows**. Fica em `NP3D_Bairro/Builds/Windows/NP3D.exe` (esta pasta não vai para o Git; para partilhar, copiar a pasta inteira).

Para o telefone: menu **NP3D > Gerar versão Android** (precisa do módulo Android, que se instala no Unity Hub). Fica em `NP3D_Bairro/Builds/Android/NP3D.apk`. Para ver o formato de telefone no computador, abrir `NP3D.exe -movel`.

## Mudar os textos e os números

Tudo está em `Assets/NP3D/Dados` e muda-se no Inspector, sem programar:

- `Negocios`: conversa, orçamento, pontos a investigar e horário dos imprevistos.
- `Medidas`: nome, custo e função do NIST CSF 2.0.
- `Imprevistos`: danos, opções e quanto cada medida protege.
- `Questionario`: as perguntas de antes e depois.

Depois de mudar custos ou danos, usem **NP3D > Testar regras**. Experimenta todos os planos possíveis e avisa se algum negócio ficar impossível ou fácil demais.

## Como está programado

| Ficheiro (em `Assets/NP3D/Scripts`) | O que faz |
|---|---|
| `GestorJogo` | Conduz o jogo de um estado para o outro |
| `InterfaceJogo` | Desenha os ecrãs (cores e tamanhos em `Interface/Interface.uss`) |
| `Simulacao` | Regras: danos, pontos e estrelas |
| `Jogador`, `CamaraJogo`, `AnimarPessoa` | Andar, câmara e animação |
| `Progresso` | Grava o progresso e o registo anónimo |
| `TesteAutomatico` | Joga tudo sozinho com `NP3D.exe -autoteste "C:\pasta\das\imagens"` |

Pontos finais: 25% diagnóstico, 50% plano, 25% decisões. Duas estrelas a partir de 60 e três a partir de 85.

## Mudar o bairro

A cena e os modelos são criados por código, só com formas simples. Não são usados pacotes de terceiros.

- `Editor/Modelos.cs` e `Editor/ModelosInterior.cs`: a forma de cada modelo e a paleta de cores.
- `Editor/ConstruirBairro.cs` e `Editor/ConstruirJogo.cs`: a posição de tudo, a luz, as salas e as ligações do jogo.
- Menu **NP3D > Construir bairro**: volta a criar os modelos e a cena. **Substitui o que tiver sido mudado à mão** na cena `Bairro`, mas não toca nos textos de `Dados`.
- Menu **NP3D > Capturar imagens**: guarda oito vistas em `Capturas`.

Todos os negócios e nomes da cena são fictícios.

## Trabalhar em grupo com o Git

```
git pull                       # antes de começar
git add -A
git commit -m "O que mudei"
git push                       # no fim
```

Combinem quem mexe em cada cena: duas pessoas a alterar a mesma cena ao mesmo tempo dá conflitos difíceis de resolver.
