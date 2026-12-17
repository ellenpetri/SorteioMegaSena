# Gerador Mega-Sena

Aplicação que gera palpites para a Mega-Sena **que nunca foram sorteados**.

Toda vez que você pede jogos, o sistema baixa o resultado de todos os concursos da Mega-Sena já realizados, monta os jogos do jeito que você escolheu e descarta qualquer combinação que já tenha saído. No fim, é só copiar os jogos com um clique.

O projeto tem duas partes que trabalham juntas:

- **API (o "motor")**: feita em .NET (C#). Baixa o histórico de sorteios e monta os jogos.
- **Tela**: feita em React. É a página que você abre no navegador para escolher as opções e ver os jogos.

> Projeto feito para estudo e prática de integração entre frontend e backend.

---

## Sumário

- [O que dá para fazer na tela](#o-que-dá-para-fazer-na-tela)
- [Como rodar no seu computador (passo a passo)](#como-rodar-no-seu-computador-passo-a-passo)
- [Problemas comuns](#problemas-comuns)
- [Para quem programa](#para-quem-programa)

---

## O que dá para fazer na tela

### 1. Dezenas por jogo

Escolha quantos números cada jogo vai ter: de **6 a 20**, como no volante da Caixa. Use os botões **−** e **+** ou digite o número.

Quanto mais números, mais caro o jogo. Os valores estão na [tabela de preços](#8-tabela-de-preços).

### 2. Quantidade de jogos

Escolha quantos jogos quer gerar: de **1 a 50** por vez, somando todos os grupos (veja o item 4).

### 3. Como montar os jogos

Cada modo aparece como um cartão, em ordem alfabética. Abaixo dos cartões, a tela explica como funciona o modo escolhido.

| Modo | O que faz |
|---|---|
| **Aleatório** | Números escolhidos totalmente ao acaso, entre todos de 01 a 60, como a Surpresinha da Caixa. Nenhum número tem preferência. |
| **Dezenas atrasadas** | Usa os **20 números que estão há mais concursos sem sair**. O sistema vê, para cada número, há quantos concursos ele não sai, separa os 20 que estão há mais tempo sem aparecer e sorteia os números do seu jogo só entre esses 20. Depois de gerar, a lista desses 20 números aparece abaixo dos jogos. |
| **Fugir dos populares** | Evita datas, sequências e desenhos que **muita gente joga**. Quando um jogo assim é sorteado, o prêmio é dividido entre mais ganhadores. O modo sorteia os números ao acaso, mas só aceita jogos que: têm pelo menos metade dos números acima de 31 (fora das datas de aniversário); não têm 3 números seguidos; não têm mais da metade dos números na mesma linha do volante (como todos entre 21 e 30); não têm mais da metade na mesma coluna do volante, ou seja, com o mesmo final (como 05, 15 e 25); e não têm mais da metade múltiplos de 5. |
| **Mais sorteadas** | Usa só os **20 números que mais saíram** na história da Mega-Sena. O sistema conta quantas vezes cada número já saiu em todos os sorteios, separa os 20 que mais apareceram e sorteia os números do seu jogo só entre esses 20. Depois de gerar, a lista desses 20 números aparece abaixo dos jogos. |
| **Pares frequentes** | Junta números que costumam **sair juntos no mesmo sorteio**. O sistema conta quantas vezes cada dupla de números saiu no mesmo sorteio. O jogo começa com um dos 20 números que mais saíram (ou com os seus números da sorte, se você escolheu algum); depois, cada número seguinte é escolhido entre os 3 que mais vezes saíram junto com os que já estão no jogo, até completar a quantidade de números pedida. |

Em todos os modos:

- nenhum jogo contém um resultado que já saiu em algum concurso. Com 6 números, isso quer dizer que o jogo não é igual a nenhum resultado; com mais números, que nenhuma das apostas de 6 que ele forma já foi sorteada;
- nenhum jogo se repete dentro do mesmo lote;
- as dezenas de cada jogo aparecem em ordem crescente.

Com muitas dezenas por jogo, pode não existir a quantidade de jogos pedida que atenda a essas regras. Por exemplo, no modo **Mais sorteadas** com 20 dezenas só existe um jogo possível (as próprias 20 dezenas), e ele já contém resultados sorteados. Nesses casos a tela avisa, e é só pedir menos jogos, menos dezenas, menos números da sorte ou trocar de modo.

> **Importante:** em cada sorteio da Mega-Sena, todas as dezenas têm exatamente a mesma chance de sair. Os modos "Mais sorteadas", "Dezenas atrasadas" e "Pares frequentes" seguem o histórico, mas **não aumentam a chance de ganhar**: um número que saiu muito não fica mais provável, e um número atrasado não está "para sair". O modo "Fugir dos populares" também não muda a chance de acertar; ele só tenta fazer com que, se você acertar, divida o prêmio com menos pessoas.

### 4. Misturar grupos de jogos

Dá para gerar, de uma vez, jogos com configurações diferentes. Por exemplo: **3 jogos de 6 dezenas no modo Mais sorteadas** e **2 jogos de 8 dezenas no modo Pares frequentes**.

- Configure o primeiro grupo normalmente (itens 1 a 3) e clique em **Adicionar outro grupo de jogos**.
- Cada grupo tem sua própria quantidade de jogos, dezenas por jogo e modo. O grupo aberto aparece com as opções; os outros mostram só o resumo (por exemplo, "3 jogos de 6 dezenas · Mais sorteadas"). Clique em **Editar** para abrir outro grupo e na lixeira para removê-lo.
- Ao gerar, todos os grupos saem juntos num resultado só, separados por um título, e nenhum jogo se repete, nem entre grupos diferentes.
- O limite de 50 jogos por vez vale para a soma de todos os grupos.

### 5. Números da sorte (opcional)

Logo abaixo dos grupos fica o cartão amarelo **Números da sorte**. Clique nele para abrir o volante e marque os números que você quer em **todos** os jogos (por exemplo, 07 e 13). O sistema completa o resto de cada jogo usando o modo escolhido. Com vários grupos, os números da sorte entram nos jogos de todos eles. Dá para marcar até um número a menos que as dezenas por jogo (do grupo com menos dezenas): em jogos de 6 dezenas, até 5 números da sorte.

Nos jogos gerados, os números da sorte aparecem em amarelo. Se os números escolhidos não combinarem com o modo (por exemplo, marcar 14, 15 e 16 no modo "Fugir dos populares", que não aceita 3 números seguidos), a tela avisa que não foi possível montar os jogos.

### 6. Valor para apostar

Logo acima do botão de gerar, a tela mostra quanto custaria apostar nos jogos escolhidos **antes de gerar**, por exemplo: `3 jogos de 7 dezenas × R$ 42,00 = R$ 126,00`. O valor muda na hora, conforme você altera as dezenas ou a quantidade. Com vários grupos, a tela mostra o valor de cada grupo e o total.

### 7. Gerar e copiar

- Clique no botão escuro **Gerar**. O texto dele acompanha a quantidade escolhida (a soma dos grupos), por exemplo "Gerar 5 jogos". A primeira geração pode levar alguns segundos, porque o sistema baixa o histórico de sorteios.
- Clique em **Copiar jogos** (ou **Copiar jogo**, quando for um só) para copiar tudo, de todos os grupos, um jogo por linha, assim:

  ```
  05 - 12 - 23 - 34 - 45 - 58
  04 - 10 - 16 - 33 - 37 - 53
  ```

  Depois é só colar onde quiser (WhatsApp, bloco de notas, e-mail...).

### 8. Tabela de preços

Abaixo do gerador há uma tabela com o preço de um jogo para cada quantidade de números, de 6 a 20. As linhas das quantidades de números usadas nos grupos ficam destacadas.

| Números no jogo | Preço do jogo |
|---:|---:|
| 6 | R$ 6,00 |
| 7 | R$ 42,00 |
| 8 | R$ 168,00 |
| 10 | R$ 1.260,00 |
| 15 | R$ 30.030,00 |
| 20 | R$ 232.560,00 |

Os preços seguem o valor oficial da Caixa: aposta simples (6 dezenas) a **R$ 6,00**, em vigor desde julho de 2025. Se a Caixa mudar o preço, basta alterar a constante `PRECO_APOSTA_SIMPLES` no começo de `front/megasena-react/src/App.tsx`; a tabela e o valor para apostar são recalculados a partir dela.

---

## Como rodar no seu computador (passo a passo)

Este passo a passo foi pensado para quem **nunca instalou nada de programação**. Ele usa o **Windows**. Se você usa Mac ou Linux, veja a seção [No Mac ou no Linux](#no-mac-ou-no-linux).

Você só precisa fazer os passos 1 a 4 **uma vez**. Nas próximas vezes, pule direto para o [passo 5](#passo-5--ligar-a-api-janela-1).

Você vai precisar de internet durante todo o processo, inclusive para gerar os jogos.

### Passo 1 – Instalar o .NET 10

O .NET é o programa que faz a API funcionar.

1. Acesse https://dotnet.microsoft.com/pt-br/download/dotnet/10.0
2. Na primeira tabela da página (a do **SDK 10.0.xxx** mais recente), procure a linha **Windows** e, na coluna **Instaladores**, clique em **x64**. Ele serve para a grande maioria dos computadores. Só escolha **Arm64** se o seu computador tiver processador ARM, como alguns notebooks Surface e Snapdragon.
3. Abra o arquivo baixado e clique em **Instalar**. Aceite as perguntas do Windows e espere terminar.

> Tem que ser a versão **10**. Se você instalar só uma versão mais nova (11, por exemplo), a API não abre. Ter outras versões instaladas junto não atrapalha.

### Passo 2 – Instalar o Node.js

O Node.js é o programa que faz a tela funcionar.

1. Acesse https://nodejs.org/pt-br
2. Clique em **Baixar Node.js®**. Na página que abrir, confira que está escolhida a versão **LTS** (é a recomendada) e baixe o **instalador para Windows (.msi)**.
3. Abra o arquivo baixado e vá clicando em **Next / Avançar** até o fim, mantendo as opções que já vêm marcadas.
   - Se aparecer uma caixa chamada **"Automatically install the necessary tools"**, **deixe desmarcada**. Ela não é necessária.

### Passo 3 – Baixar o projeto

1. Acesse https://github.com/ellenpetri/SorteioMegaSena
2. Clique no botão verde **Code** e depois em **Download ZIP**.
3. Vá até a pasta **Downloads**, clique com o botão direito no arquivo `SorteioMegaSena-main.zip` e escolha **Extrair tudo...** → **Extrair**.
4. Vai aparecer uma pasta chamada `SorteioMegaSena-main`. Entre nela até ver as pastas `back` e `front` e o arquivo `README.md`. **Essa é a pasta do projeto.** Se quiser, mova-a para um lugar fácil de achar, como a Área de Trabalho.

> **Como abrir o terminal na pasta do projeto** (você vai usar isso nos próximos passos):
> abra a pasta do projeto no Explorador de Arquivos, clique na **barra de endereço** lá em cima (onde aparece o caminho da pasta), apague o que estiver escrito, digite `cmd` e aperte **Enter**. Vai abrir uma janela preta (o **Prompt de Comando**) já dentro da pasta do projeto.
>
> Nessa janela, você digita (ou cola com **Ctrl + V**) um comando e aperta **Enter** para executar.

### Passo 4 – Liberar o certificado de segurança (HTTPS)

A tela conversa com a API por uma conexão segura (HTTPS). Para o navegador aceitar essa conexão no seu computador, é preciso liberar um certificado de desenvolvimento. É feito uma vez só.

1. Abra o terminal na pasta do projeto (veja o quadro acima).
2. Digite o comando abaixo e aperte **Enter**:

   ```
   dotnet dev-certs https --trust
   ```

3. Vai aparecer um **Aviso de Segurança** do Windows perguntando se você quer instalar um certificado para `localhost`. Clique em **Sim**.
4. Pode fechar essa janela.

> Se aparecer a mensagem `'dotnet' não é reconhecido...`, veja [Problemas comuns](#problemas-comuns).

### Passo 5 – Ligar a API (janela 1)

1. Abra o terminal na pasta do projeto.
2. Digite os dois comandos abaixo, um de cada vez, apertando **Enter** depois de cada um:

   ```
   cd back\SorteioMegaAPI
   ```

   ```
   dotnet run --launch-profile https
   ```

3. Na primeira vez, ele baixa algumas coisas e demora um pouco mais. Espere até aparecer:

   ```
   Now listening on: https://localhost:7119
   ```

4. **Não feche essa janela.** A API fica ligada enquanto ela estiver aberta. Pode minimizá-la.

### Passo 6 – Ligar a tela (janela 2)

1. Abra **outro** terminal na pasta do projeto (repita o truque da barra de endereço). Agora você terá duas janelas pretas abertas.
2. Digite:

   ```
   cd front\megasena-react
   ```

3. **Só na primeira vez**, instale as dependências da tela (leva de 1 a 3 minutos; avisos em amarelo são normais):

   ```
   npm install
   ```

4. Ligue a tela:

   ```
   npm run dev
   ```

5. Espere até aparecer algo assim:

   ```
   ➜  Local:   http://localhost:5173/
   ```

6. **Não feche essa janela também.**

### Passo 7 – Usar

Abra o navegador (Chrome, Edge, Firefox...) e acesse:

**http://localhost:5173**

Pronto! Escolha as opções e clique no botão **Gerar**.

### Como desligar

Em cada uma das duas janelas pretas, aperte **Ctrl + C**. Se aparecer a pergunta `Deseja finalizar o arquivo em lotes (S/N)?`, digite `S` e aperte **Enter**. Depois pode fechar as janelas.

### Da próxima vez

Não precisa instalar nada de novo. Faça só:

1. **Janela 1:** abra o terminal na pasta do projeto e rode `cd back\SorteioMegaAPI` e depois `dotnet run --launch-profile https`.
2. **Janela 2:** abra outro terminal na pasta do projeto e rode `cd front\megasena-react` e depois `npm run dev`.
3. Acesse http://localhost:5173 no navegador.

### No Mac ou no Linux

Os passos são os mesmos, com estas diferenças:

- **Passo 1 e 2:** nos sites, escolha o instalador para o seu sistema (no Mac, **Arm64** para Macs com chip Apple M1/M2/M3/M4 e **x64** para Macs com processador Intel).
- **Terminal:** no Mac, abra o aplicativo **Terminal** (procure por "Terminal" no Spotlight). Para entrar na pasta do projeto, digite `cd ` (com um espaço no final), arraste a pasta do projeto para dentro da janela do Terminal e aperte **Enter**.
- **Passo 4:** o Mac pede a senha do seu usuário para liberar o certificado. No Linux, o `--trust` pode não funcionar em todas as distribuições; se a tela mostrar `Failed to fetch`, siga a dica do certificado em [Problemas comuns](#problemas-comuns).
- **Barras nos caminhos:** use `/` em vez de `\`. Ou seja, `cd back/SorteioMegaAPI` e `cd front/megasena-react`.
- **Para desligar:** **Ctrl + C** (não há pergunta de S/N).

---

## Problemas comuns

**`'dotnet' não é reconhecido como um comando interno...` (ou o mesmo com `node` ou `npm`)**
O terminal foi aberto antes da instalação terminar. Feche todas as janelas pretas e abra de novo. Se continuar, reinstale o programa (passo 1 para `dotnet`, passo 2 para `node` e `npm`) e reinicie o computador.

**A tela mostra `Failed to fetch`**
A tela não está conseguindo falar com a API. Confira, nesta ordem:
1. A janela 1 (API) está aberta e mostrou `Now listening on: https://localhost:7119`? Se não, refaça o [passo 5](#passo-5--ligar-a-api-janela-1).
2. O certificado foi liberado? Refaça o [passo 4](#passo-4--liberar-o-certificado-de-segurança-https) e depois **feche e abra o navegador de novo**.
3. Se ainda não funcionar, abra https://localhost:7119/api/MegaSena/sortear no navegador. Se aparecer um aviso de "conexão não particular" ou "não segura", clique em **Avançado** → **Continuar para localhost**. Depois volte para http://localhost:5173 e tente de novo.

**Ao rodar a API aparece `You must install or update .NET to run this application` mencionando `Microsoft.AspNetCore.App` versão `10.0.0`**
Falta a versão 10 do .NET. Instale-a pelo [passo 1](#passo-1--instalar-o-net-10).

**Ao rodar `npm` aparece `a execução de scripts foi desabilitada neste sistema`**
Você abriu o **PowerShell** em vez do **Prompt de Comando**. Abra o terminal pelo truque da barra de endereço digitando `cmd`, como no passo 3, e rode o comando de novo.

**A tela mostra `Erro: Erro ao baixar o histórico de sorteios...`**
O site de onde vem o histórico de sorteios demorou ou está fora do ar, ou o computador está sem internet. Espere um pouco e clique em **Gerar** de novo.

**A tela mostra `Erro: Não foi possível montar ... jogo(s) inédito(s) com essas opções`**
Com as opções escolhidas não existem jogos suficientes que respeitem as regras (não conter resultados já sorteados, não se repetir e, no modo **Fugir dos populares**, seguir as condições dele). Isso costuma acontecer com muitas dezenas por jogo, principalmente nos modos **Mais sorteadas** e **Dezenas atrasadas**, ou com números da sorte que não combinam com o modo. Peça menos jogos, menos dezenas por jogo, desmarque algum número da sorte ou troque de modo. Com vários grupos, a mensagem começa com o número do grupo que não deu certo (por exemplo, `Grupo 2: ...`).

**Aparece `address already in use` na janela da API**
Já existe outra janela com a API ligada. Feche as janelas pretas antigas (Ctrl + C) e rode de novo.

**A tela abriu em outro endereço, como `http://localhost:5174`**
Já havia uma tela ligada em outra janela. Use o endereço que aparecer na mensagem `Local:` ou feche a janela antiga e rode de novo.

---

## Para quem programa

### Tecnologias

- **Backend:** .NET 10, ASP.NET Core Web API
- **Frontend:** React 19, TypeScript, Vite 7, Tailwind CSS 4, ícones lucide-react
- **Histórico de sorteios:** API pública e não oficial https://loteriascaixa-api.herokuapp.com/api/megasena, baixada a cada geração (o download em Excel do site da Caixa passou a responder 404)

### Estrutura

```
back/SorteioMegaAPI/
  Controllers/MegaSenaController.cs   rotas GET e POST /api/MegaSena/sortear
  Service/ExcelMegaSenaService.cs     baixa e lê o histórico de sorteios
  Service/SortearNumerosService.cs    regras dos cinco modos de geração e dos números da sorte
  SorteioMegaAPI.http                 exemplos de chamadas à API
front/megasena-react/
  src/App.tsx                         tela inteira (grupos, opções, valor, jogos, cópia e tabela de preços)
```

### Rodando pelo Visual Studio

Abra `back/SorteioMegaSenaAPI.slnx`, escolha o perfil **https** e aperte **F5**. A API sobe em `https://localhost:7119` (HTTPS) e `http://localhost:5234` (HTTP). A tela chama sempre o endereço HTTPS, definido em `API_URL` no começo de `src/App.tsx`.

### API

A API tem duas formas de pedir jogos, na mesma rota `/api/MegaSena/sortear`:

- **GET**: um único grupo de jogos, com as opções na própria URL. Bom para testar no navegador.
- **POST**: vários grupos de uma vez, cada um com sua quantidade, dezenas e modo. É o que a tela usa.

Com a API ligada, abra **https://localhost:7119/swagger** no navegador para ver as rotas e testá-las sem a tela (botão **Try it out**). Essa página só existe no ambiente de desenvolvimento, que é o usado pelo `dotnet run --launch-profile https` e pelo F5 do Visual Studio. O arquivo `back/SorteioMegaAPI/SorteioMegaAPI.http` traz exemplos prontos para rodar no Visual Studio ou no VS Code (com a extensão REST Client).

#### GET: um grupo

`GET https://localhost:7119/api/MegaSena/sortear?quantidade=5&dezenas=7&modo=maisSorteadas&fixos=7&fixos=13`

Parâmetros (opcionais):

- `quantidade`: quantos jogos gerar, de 1 a 50 (padrão 1). Fora desse intervalo responde `400`.
- `dezenas`: quantas dezenas por jogo, de 6 a 20 (padrão 6). Fora desse intervalo responde `400`.
- `modo`: como montar os jogos (padrão `aleatorio`). Valor inválido responde `400`.
  - `aleatorio`: dezenas sorteadas entre todas as de 01 a 60.
  - `maisSorteadas`: dezenas sorteadas entre as 20 que mais saíram no histórico.
  - `atrasadas`: dezenas sorteadas entre as 20 cuja última aparição é a mais antiga (empates resolvidos pela menor dezena).
  - `pares`: começa pelos números da sorte (ou, sem eles, por uma das 20 dezenas que mais saíram) e acrescenta, uma a uma, uma das 3 dezenas com mais ocorrências conjuntas com as já escolhidas.
  - `menosPopulares`: dezenas ao acaso, aceitando só jogos com pelo menos metade das dezenas acima de 31, sem 3 números seguidos e com no máximo metade das dezenas na mesma linha do volante, na mesma coluna (mesmo final) ou múltiplas de 5.
- `fixos`: números da sorte, de 1 a 60, que entram em todos os jogos; o modo completa o resto. Repita o parâmetro para cada número (`fixos=7&fixos=13`). No máximo uma dezena a menos que `dezenas`; acima disso, ou fora de 1 a 60, responde `400`.

Exemplo de resposta no modo `maisSorteadas`:

```json
{
  "jogos": [[5, 10, 23, 33, 37, 53], [4, 11, 16, 30, 35, 44]],
  "dezenasDoModo": [4, 5, 10, 11, 16, 17, 23, 27, 28, 30, 32, 33, 34, 35, 37, 38, 42, 43, 44, 53]
}
```

`dezenasDoModo` traz as 20 dezenas usadas nos modos `maisSorteadas` e `atrasadas`; nos outros vem `null`.

#### POST: vários grupos

`POST https://localhost:7119/api/MegaSena/sortear` com o corpo em JSON:

```json
{
  "grupos": [
    { "quantidade": 3, "dezenas": 6, "modo": "maisSorteadas" },
    { "quantidade": 2, "dezenas": 8, "modo": "pares" }
  ],
  "fixos": [7, 13]
}
```

- `grupos`: pelo menos um. Cada grupo aceita os mesmos valores de `quantidade`, `dezenas` e `modo` do GET (`modo` é opcional, padrão `aleatorio`). A soma das quantidades vai até 50.
- `fixos` (opcional): números da sorte, que entram nos jogos de todos os grupos. No máximo uma dezena a menos que o grupo com menos dezenas.

Valores inválidos respondem `400`; com mais de um grupo, a mensagem diz qual (por exemplo, `Grupo 2: As dezenas por jogo devem estar entre 6 e 20.`). A resposta traz um item por grupo, na ordem pedida:

```json
{
  "grupos": [
    { "quantidade": 3, "dezenas": 6, "modo": "maisSorteadas", "jogos": [[7, 10, 13, 33, 37, 53], ...], "dezenasDoModo": [4, 5, 10, ...] },
    { "quantidade": 2, "dezenas": 8, "modo": "pares", "jogos": [[7, 10, 13, 23, 33, 34, 37, 53], ...], "dezenasDoModo": null }
  ]
}
```

#### Regras que valem para as duas formas

Nenhum jogo gerado contém um resultado já sorteado (todas as suas combinações de 6 são inéditas) nem repete outro jogo da mesma geração, mesmo de outro grupo. Se não for possível montar a quantidade pedida com essas regras, responde `500` com a mensagem `Erro: Não foi possível montar ...` (no POST com vários grupos, precedida do grupo, como `Erro: Grupo 1: Não foi possível montar ...`).
