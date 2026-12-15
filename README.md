# NP3D: Negócio Protegido

Protótipo 3D do Grupo G8 sobre cibersegurança para pequenas organizações.
Disciplina de Software Educativo, ISCED. Feito em Unity 6 LTS (6000.0.85f2).

![Vista geral do bairro](NP3D_Bairro/Capturas/01_bairro.png)

## Projectos

| Pasta | O que é |
|---|---|
| `NP3D_Bairro` | Bairro low-poly à volta da Rua do Comércio. É a versão com o novo estilo visual. |
| `NP3D_G8` | Primeira cena 3D, entregue no E2. |

## Abrir

1. No Unity Hub: **Projectos > Adicionar > Adicionar projecto do disco** e escolher a pasta `NP3D_Bairro`.
2. Abrir a cena `Assets/NP3D/Cenas/Bairro`.
3. Carregar em Play.

Controlos: arrastar com o botão esquerdo roda a câmara, a roda do rato aproxima, e as setas ou WASD deslocam a vista.

## Mudar o bairro

A cena e os modelos são criados por código, só com formas simples. Não são usados pacotes de terceiros.

- `Assets/NP3D/Prefabs`: casas, lojas, carros e árvores prontos a arrastar para uma cena.
- `Assets/NP3D/Editor/Modelos.cs`: a forma de cada modelo e a paleta de cores.
- `Assets/NP3D/Editor/ConstruirBairro.cs`: a posição de tudo, a luz e a lista de lojas.
- Menu **NP3D > Construir bairro**: volta a criar os modelos e a cena. **Substitui o que tiver sido mudado à mão** na cena `Bairro`, por isso guardem uma cópia com outro nome antes.
- Menu **NP3D > Capturar imagens**: guarda cinco vistas em `Capturas`.

Todos os negócios e nomes da cena são fictícios.

## Trabalhar em grupo com o Git

```
git pull                       # antes de começar
git add -A
git commit -m "O que mudei"
git push                       # no fim
```

Combinem quem mexe em cada cena: duas pessoas a alterar a mesma cena ao mesmo tempo dá conflitos difíceis de resolver.
