## Gerador Mega Sena
Este projeto é um gerador de números da Mega-Sena feito em React com TypeScript no frontend e uma
API em .NET no backend.
A aplicação busca 6 números aleatórios entre 01 e 60 e exibe em um layout simples e responsivo.
O objetivo do projeto é estudo, prática de integração entre frontend e backend e uso de Tailwind CSS.

## Funcionalidades
- Busca dos sorteios já realizados da Mega-Sena (quando disponível)
- Geração de 1 a 50 jogos de 6 números de uma vez, sem repetir jogos já sorteados
- Três modos de montar os jogos: aleatório, só com as dezenas que mais saíram ou com as dezenas que mais saíram juntas (pares frequentes)
- Exibição visual dos números sorteados
- Botão para copiar os jogos gerados (um jogo por linha)
- Botão para gerar novos números
- Mensagem de erro em caso de falha na API

## Como rodar o frontend
1. Acessar a pasta do frontend.
2. Instalar as dependências com o comando: npm install
3. Rodar o projeto com o comando: npm run dev
4. A aplicação ficará disponível em http://localhost:5173
   
## Como rodar o backend
1. Abrir a pasta do projeto backend no Visual Studio.
2. Verificar se o projeto está configurado para usar HTTPS.
3. Executar o projeto pressionando F5 ou pelo botão Executar.
4. A API será iniciada normalmente em https://localhost:7119

## Integração com a API
A aplicação consome a seguinte rota:
https://localhost:7119/api/MegaSena/sortear?quantidade=5&modo=maisSorteadas

Parâmetros (opcionais):
- `quantidade`: quantos jogos gerar, de 1 a 50 (padrão 1)
- `modo`: como montar os jogos (padrão `aleatorio`)
  - `aleatorio`: 6 dezenas quaisquer de 01 a 60
  - `maisSorteadas`: 6 dezenas sorteadas entre as 20 que mais saíram no histórico
  - `pares`: começa por uma das 20 dezenas que mais saíram e acrescenta, uma a uma, uma das 3 dezenas que mais saíram junto com as já escolhidas

Nenhum jogo gerado repete um resultado já sorteado nem outro jogo do mesmo lote. Exemplo de resposta:
```json
{
  "jogos": [[5, 12, 23, 34, 45, 58], [4, 10, 16, 33, 37, 53]],
  "dezenasMaisSorteadas": [4, 5, 10, 11, 16, 17, 23, 27, 28, 30, 32, 33, 34, 35, 37, 38, 42, 43, 44, 53]
}
```
`dezenasMaisSorteadas` só vem preenchido no modo `maisSorteadas`; nos outros vem `null`.

## Observação
Este projeto foi desenvolvido apenas para fins de estudo e prática
