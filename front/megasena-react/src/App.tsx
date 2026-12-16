import { useState } from "react";
import { Check, Clover, Copy, Minus, Plus, RefreshCw } from "lucide-react";

const API_URL = "https://localhost:7119/api/MegaSena/sortear";
const QUANTIDADE_MAXIMA = 50;
const DEZENAS_MINIMAS = 6;
const DEZENAS_MAXIMAS = 20;

// Preço oficial da aposta simples (6 dezenas) na Caixa, em vigor desde julho de 2025.
const PRECO_APOSTA_SIMPLES = 6;
const URL_CAIXA = "https://loterias.caixa.gov.br/Paginas/Mega-Sena.aspx";

const AVISO_HISTORICO =
  "Seguir o histórico não aumenta a chance de ganhar: em cada sorteio, todos os 60 números têm exatamente a mesma chance de sair.";

type Modo = "aleatorio" | "maisSorteadas" | "atrasadas" | "pares" | "menosPopulares";

type InfoModo = {
  valor: Modo;
  titulo: string;
  resumo: string;
  detalhe: string;
  // Condições listadas abaixo do detalhe, quando o modo tem regras.
  regras?: string[];
  aviso?: string;
  // Como chamar o grupo de 20 dezenas que a API devolve nesse modo.
  grupo?: string;
};

const MODOS: InfoModo[] = [
  {
    valor: "aleatorio",
    titulo: "Aleatório",
    resumo: "Números escolhidos totalmente ao acaso, entre todos de 01 a 60.",
    detalhe:
      "Cada número do jogo é sorteado ao acaso entre os 60 do volante, como a Surpresinha da Caixa. Nenhum número tem preferência.",
  },
  {
    valor: "maisSorteadas",
    titulo: "Mais sorteadas",
    resumo: "Usa só os 20 números que mais saíram na história da Mega-Sena.",
    detalhe:
      "O sistema conta quantas vezes cada número já saiu em todos os sorteios da Mega-Sena, separa os 20 que mais apareceram e sorteia os números do seu jogo só entre esses 20. Depois de gerar, a lista desses 20 números aparece abaixo dos jogos.",
    aviso: AVISO_HISTORICO,
    grupo: "as 20 mais sorteadas",
  },
  {
    valor: "atrasadas",
    titulo: "Dezenas atrasadas",
    resumo: "Usa os 20 números que estão há mais concursos sem sair.",
    detalhe:
      "O sistema vê, para cada número, há quantos concursos ele não sai. Separa os 20 que estão há mais tempo sem aparecer e sorteia os números do seu jogo só entre esses 20. Depois de gerar, a lista desses 20 números aparece abaixo dos jogos.",
    aviso:
      "Um número atrasado não fica com mais chance de sair: em cada sorteio, todos os 60 números têm exatamente a mesma chance.",
    grupo: "as 20 mais atrasadas",
  },
  {
    valor: "pares",
    titulo: "Pares frequentes",
    resumo: "Junta números que costumam sair juntos no mesmo sorteio.",
    detalhe:
      "O sistema conta quantas vezes cada dupla de números saiu no mesmo sorteio. O jogo começa com um dos 20 números que mais saíram (ou com os seus números da sorte, se você escolheu algum). Depois, cada número seguinte é escolhido entre os 3 que mais vezes saíram junto com os que já estão no jogo, até completar a quantidade de números pedida.",
    aviso: AVISO_HISTORICO,
  },
  {
    valor: "menosPopulares",
    titulo: "Fugir dos populares",
    resumo: "Evita datas, sequências e desenhos que muita gente joga.",
    detalhe:
      "Muita gente aposta em datas de aniversário, sequências e desenhos no volante. Quando um jogo assim é sorteado, o prêmio é dividido entre mais ganhadores. Este modo sorteia os números ao acaso, mas só aceita jogos que:",
    regras: [
      "têm pelo menos metade dos números acima de 31, fora das datas;",
      "não têm 3 números seguidos, como 14, 15 e 16;",
      "não têm mais da metade dos números na mesma linha do volante (por exemplo, todos entre 21 e 30);",
      "não têm mais da metade dos números na mesma coluna do volante, ou seja, com o mesmo final (como 05, 15 e 25);",
      "não têm mais da metade dos números múltiplos de 5.",
    ],
    aviso:
      "A chance de acertar é a mesma de qualquer outro jogo. A diferença é que, se você acertar, tende a dividir o prêmio com menos pessoas.",
  },
];

// Os cartões aparecem em ordem alfabética do título, independentemente da ordem da lista acima.
MODOS.sort((a, b) => a.titulo.localeCompare(b.titulo, "pt-BR"));

type RespostaSorteio = {
  jogos: number[][];
  grupoDezenas: number[] | null;
};

// O que foi gerado, junto com as opções usadas, para a lista não mudar se as opções forem alteradas depois.
type Resultado = RespostaSorteio & { modo: Modo; fixos: number[] };

const formatar = (n: number) => n.toString().padStart(2, "0");

const reais = new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" });

// Quantas apostas simples (combinações de 6 dezenas) um jogo de n dezenas cobre: C(n, 6).
function combinacoes(n: number) {
  let total = 1;
  for (let i = 0; i < 6; i++) total = (total * (n - i)) / (i + 1);
  return total;
}

const precoJogo = (dezenas: number) => combinacoes(dezenas) * PRECO_APOSTA_SIMPLES;

// navigator.clipboard só existe em contexto seguro (https/localhost) e pode ser negado pelo navegador;
// nesses casos copia por um textarea temporário.
async function copiarTexto(texto: string) {
  try {
    await navigator.clipboard.writeText(texto);
    return;
  } catch {
    const textarea = document.createElement("textarea");
    textarea.value = texto;
    textarea.style.position = "fixed";
    textarea.style.opacity = "0";
    document.body.appendChild(textarea);
    textarea.select();
    const copiou = document.execCommand("copy");
    textarea.remove();
    if (!copiou) throw new Error("Falha ao copiar");
  }
}

type ContadorProps = {
  id: string;
  rotulo: string;
  valor: number;
  min: number;
  max: number;
  onChange: (valor: number) => void;
};

function Contador({ id, rotulo, valor, min, max, onChange }: ContadorProps) {
  // Texto separado do valor para permitir apagar e digitar livremente; ao sair do campo volta ao valor válido.
  const [texto, setTexto] = useState(String(valor));
  const limitar = (n: number) => Math.min(max, Math.max(min, n));

  function alterar(n: number) {
    const novo = limitar(n);
    setTexto(String(novo));
    onChange(novo);
  }

  return (
    <div className="rounded-xl border border-slate-200 p-4">
      <label htmlFor={id} className="block text-sm font-medium text-slate-700 mb-2">
        {rotulo}
      </label>
      <div className="flex items-center gap-2">
        <button
          type="button"
          onClick={() => alterar(valor - 1)}
          disabled={valor <= min}
          className="w-10 h-10 flex items-center justify-center rounded-lg bg-slate-100 hover:bg-slate-200 text-slate-700 disabled:opacity-40"
          aria-label={`Diminuir ${rotulo.toLowerCase()}`}
        >
          <Minus className="w-4 h-4" />
        </button>
        <input
          id={id}
          type="text"
          inputMode="numeric"
          value={texto}
          onChange={(e) => {
            const digitos = e.target.value.replace(/\D/g, "").slice(0, 2);
            setTexto(digitos);
            const n = parseInt(digitos, 10);
            if (!Number.isNaN(n)) onChange(limitar(n));
          }}
          onBlur={() => setTexto(String(valor))}
          className="w-16 h-10 text-center rounded-lg border border-slate-300 text-slate-800 font-semibold focus:outline-none focus:ring-2 focus:ring-emerald-500"
        />
        <button
          type="button"
          onClick={() => alterar(valor + 1)}
          disabled={valor >= max}
          className="w-10 h-10 flex items-center justify-center rounded-lg bg-slate-100 hover:bg-slate-200 text-slate-700 disabled:opacity-40"
          aria-label={`Aumentar ${rotulo.toLowerCase()}`}
        >
          <Plus className="w-4 h-4" />
        </button>
        <span className="text-xs text-slate-400 ml-1">
          {min} a {max}
        </span>
      </div>
    </div>
  );
}

function TabelaPrecos({ dezenasSelecionadas }: { dezenasSelecionadas: number }) {
  const linhas = Array.from({ length: DEZENAS_MAXIMAS - DEZENAS_MINIMAS + 1 }, (_, i) => DEZENAS_MINIMAS + i);

  return (
    <div className="w-full max-w-3xl bg-white rounded-2xl shadow-2xl p-8 md:p-12">
      <h2 className="text-lg md:text-xl font-semibold text-slate-800 mb-4">Preço por jogo</h2>

      <table className="w-full text-sm">
        <thead>
          <tr className="text-slate-500 border-b border-slate-200">
            <th className="py-2 px-2 text-left font-medium">Números no jogo</th>
            <th className="py-2 px-2 text-right font-medium">Preço do jogo</th>
          </tr>
        </thead>
        <tbody>
          {linhas.map((n) => {
            const selecionada = n === dezenasSelecionadas;
            return (
              <tr
                key={n}
                aria-current={selecionada ? "true" : undefined}
                className={`border-b border-slate-100 ${
                  selecionada ? "bg-emerald-50 font-semibold text-emerald-800" : "text-slate-700"
                }`}
              >
                <td className="py-2 px-2">{n}</td>
                <td className="py-2 px-2 text-right tabular-nums">{reais.format(precoJogo(n))}</td>
              </tr>
            );
          })}
        </tbody>
      </table>

      <p className="text-xs text-slate-400 mt-4">
        Valores da Caixa: aposta simples de 6 dezenas a {reais.format(PRECO_APOSTA_SIMPLES)}, em vigor desde julho de
        2025. Confira em{" "}
        <a href={URL_CAIXA} target="_blank" rel="noreferrer" className="underline hover:text-slate-600">
          loterias.caixa.gov.br
        </a>
        .
      </p>
    </div>
  );
}

type NumerosDaSorteProps = {
  fixos: number[];
  maximo: number;
  onChange: (fixos: number[]) => void;
};

function NumerosDaSorte({ fixos, maximo, onChange }: NumerosDaSorteProps) {
  const cheio = fixos.length >= maximo;

  function alternar(n: number) {
    if (fixos.includes(n)) onChange(fixos.filter((f) => f !== n));
    else if (!cheio) onChange([...fixos, n].sort((a, b) => a - b));
  }

  return (
    <section aria-labelledby="numeros-da-sorte" className="rounded-2xl border-2 border-amber-300 bg-amber-50 p-5">
      <div className="flex items-start gap-3">
        <span className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-amber-400 text-white">
          <Clover className="h-5 w-5" />
        </span>
        <div>
          <h2 id="numeros-da-sorte" className="flex flex-wrap items-center gap-2 text-base font-semibold text-amber-900">
            Números da sorte
            <span className="rounded-full bg-amber-200 px-2 py-0.5 text-xs font-medium text-amber-800">opcional</span>
          </h2>
          <p className="mt-1 text-sm text-amber-900/80">
            Tem números que você sempre joga? Marque no volante abaixo e eles entram em <strong>todos</strong> os jogos.
            O sistema completa o resto de cada jogo usando o modo escolhido acima.
          </p>
        </div>
      </div>

      <div role="group" aria-label="Volante para marcar os números da sorte" className="mt-4 grid max-w-md grid-cols-10 gap-1">
        {Array.from({ length: 60 }, (_, i) => i + 1).map((n) => {
          const marcado = fixos.includes(n);
          return (
            <button
              key={n}
              type="button"
              aria-pressed={marcado}
              disabled={!marcado && cheio}
              onClick={() => alternar(n)}
              className={`aspect-square rounded-md text-xs font-semibold transition-colors disabled:opacity-40 ${
                marcado
                  ? "bg-amber-500 text-white shadow-sm"
                  : "bg-white text-slate-700 ring-1 ring-amber-200 hover:bg-amber-100"
              }`}
            >
              {formatar(n)}
            </button>
          );
        })}
      </div>

      <div className="mt-3 flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-amber-900/80">
        <span>
          {fixos.length > 0 ? (
            <>
              Marcados: <strong>{fixos.map(formatar).join(" ")}</strong> ({fixos.length} de {maximo})
            </>
          ) : (
            <>
              Você pode marcar até {maximo} {maximo === 1 ? "número" : "números"}: um a menos que as dezenas por jogo.
            </>
          )}
        </span>
        {fixos.length > 0 && (
          <button type="button" onClick={() => onChange([])} className="font-medium underline hover:text-amber-900">
            Limpar números da sorte
          </button>
        )}
      </div>
    </section>
  );
}

export default function App() {
  const [quantidade, setQuantidade] = useState(1);
  const [dezenas, setDezenas] = useState(DEZENAS_MINIMAS);
  const [modo, setModo] = useState<Modo>("aleatorio");
  const [fixos, setFixos] = useState<number[]>([]);
  const [resultado, setResultado] = useState<Resultado | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [copiado, setCopiado] = useState(false);

  const modoSelecionado = MODOS.find((m) => m.valor === modo) ?? MODOS[0];
  const jogos = resultado?.jogos ?? [];
  const grupoDoResultado = MODOS.find((m) => m.valor === resultado?.modo)?.grupo;

  async function fetchFromApi() {
    setLoading(true);
    setError(null);
    setCopiado(false);

    try {
      const params = new URLSearchParams({
        quantidade: String(quantidade),
        dezenas: String(dezenas),
        modo,
      });
      fixos.forEach((n) => params.append("fixos", String(n)));

      const res = await fetch(`${API_URL}?${params}`);
      if (!res.ok) throw new Error((await res.text()) || `Erro HTTP ${res.status}`);

      const data: RespostaSorteio = await res.json();
      if (!Array.isArray(data?.jogos)) throw new Error("Resposta inválida da API");

      setResultado({ ...data, modo, fixos });
    } catch (err) {
      setError(err instanceof Error ? err.message : "Erro ao chamar API");
      setResultado(null);
    } finally {
      setLoading(false);
    }
  }

  async function copiarJogos() {
    const texto = jogos.map((jogo) => jogo.map(formatar).join(" - ")).join("\n");

    try {
      await copiarTexto(texto);
      setError(null);
      setCopiado(true);
      setTimeout(() => setCopiado(false), 2000);
    } catch {
      setError("Não foi possível copiar para a área de transferência");
    }
  }

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 to-slate-100 flex flex-col items-center justify-center gap-6 p-6">
      <div className="w-full max-w-3xl bg-white rounded-2xl shadow-2xl p-8 md:p-12">
        <div className="text-center mb-8">
          <h1 className="text-2xl md:text-3xl font-semibold text-slate-800">Gerador Mega Sena</h1>
          <p className="text-sm md:text-base text-slate-500 mt-2">Gere jogos que ainda não foram sorteados</p>
        </div>

        <div className="space-y-4 mb-6">
          <div className="grid gap-4 md:grid-cols-2">
            <Contador
              id="dezenas"
              rotulo="Dezenas por jogo"
              valor={dezenas}
              min={Math.max(DEZENAS_MINIMAS, fixos.length + 1)}
              max={DEZENAS_MAXIMAS}
              onChange={setDezenas}
            />
            <Contador
              id="quantidade"
              rotulo="Quantidade de jogos"
              valor={quantidade}
              min={1}
              max={QUANTIDADE_MAXIMA}
              onChange={setQuantidade}
            />
          </div>

          <div>
            <span id="modo-label" className="block text-sm font-medium text-slate-700 mb-2">
              Como montar os jogos
            </span>
            <div role="radiogroup" aria-labelledby="modo-label" className="grid gap-3 sm:grid-cols-2 md:grid-cols-3">
              {MODOS.map((m) => {
                const selecionado = modo === m.valor;
                return (
                  <button
                    key={m.valor}
                    type="button"
                    role="radio"
                    aria-checked={selecionado}
                    onClick={() => setModo(m.valor)}
                    className={`rounded-xl border-2 p-4 text-left transition-colors ${
                      selecionado
                        ? "border-emerald-500 bg-emerald-50"
                        : "border-slate-200 hover:bg-slate-50"
                    }`}
                  >
                    <span className={`block text-sm font-medium ${selecionado ? "text-emerald-800" : "text-slate-700"}`}>
                      {m.titulo}
                    </span>
                    <span className="block text-xs text-slate-500 mt-1">{m.resumo}</span>
                  </button>
                );
              })}
            </div>

            <div aria-live="polite" className="mt-3 rounded-xl border border-emerald-200 bg-emerald-50/60 p-4 text-sm">
              <span className="block font-medium text-emerald-900">Como funciona o modo {modoSelecionado.titulo}</span>
              <p className="mt-1 text-slate-700">{modoSelecionado.detalhe}</p>
              {modoSelecionado.regras && (
                <ul className="mt-1 list-disc pl-5 text-slate-700">
                  {modoSelecionado.regras.map((regra) => (
                    <li key={regra}>{regra}</li>
                  ))}
                </ul>
              )}
              {fixos.length > 0 && (
                <p className="mt-2 text-slate-700">
                  Seus números da sorte ({fixos.map(formatar).join(" ")}) entram em todos os jogos; o modo escolhe os
                  outros.
                </p>
              )}
              <p className="mt-2 text-slate-600">
                Em todos os modos, nenhum jogo gerado contém um resultado que já saiu em algum concurso.
              </p>
              {modoSelecionado.aviso && <p className="mt-2 text-xs text-slate-500">{modoSelecionado.aviso}</p>}
            </div>
          </div>

          <NumerosDaSorte fixos={fixos} maximo={dezenas - 1} onChange={setFixos} />
        </div>

        <div className="mb-4 rounded-xl bg-slate-50 px-4 py-3 flex flex-wrap items-center justify-between gap-2">
          <div>
            <span className="block text-sm font-medium text-slate-700">Valor para apostar</span>
            <span className="block text-xs text-slate-500 mt-1">
              {quantidade} {quantidade === 1 ? "jogo" : "jogos"} de {dezenas} dezenas ×{" "}
              {reais.format(precoJogo(dezenas))}
            </span>
          </div>
          <span className="text-xl font-semibold text-slate-800 tabular-nums">
            {reais.format(quantidade * precoJogo(dezenas))}
          </span>
        </div>

        {error && (
          <div className="mb-4 text-center">
            <span className="text-sm text-red-600">{error}</span>
          </div>
        )}

        <div className="mb-6">
          <button
            onClick={fetchFromApi}
            disabled={loading}
            className="w-full flex items-center justify-center gap-3 bg-slate-800 hover:bg-slate-900 text-white py-4 px-6 rounded-xl shadow-lg transition-colors disabled:opacity-60 disabled:cursor-not-allowed"
            aria-label="Gerar jogos"
          >
            <RefreshCw className={`w-5 h-5 ${loading ? "animate-spin" : ""}`} />
            <span className="font-medium">
              {loading ? "Carregando..." : quantidade === 1 ? "Gerar 1 jogo" : `Gerar ${quantidade} jogos`}
            </span>
          </button>
        </div>

        {jogos.length > 0 && (
          <div className="mb-6">
            <div className="flex items-center justify-between mb-3">
              <span className="text-sm font-medium text-slate-700">
                {jogos.length === 1 ? "1 jogo gerado" : `${jogos.length} jogos gerados`}
              </span>
              <button
                type="button"
                onClick={copiarJogos}
                className={`flex items-center gap-2 text-sm font-medium px-3 py-2 rounded-lg transition-colors ${
                  copiado ? "bg-emerald-100 text-emerald-700" : "bg-slate-100 hover:bg-slate-200 text-slate-700"
                }`}
              >
                {copiado ? <Check className="w-4 h-4" /> : <Copy className="w-4 h-4" />}
                {copiado ? "Copiado!" : jogos.length === 1 ? "Copiar jogo" : "Copiar jogos"}
              </button>
            </div>

            <ul className="space-y-2">
              {jogos.map((jogo, idx) => (
                <li key={idx} className="flex items-center gap-3 rounded-xl bg-slate-50 px-3 py-2">
                  <span className="w-8 shrink-0 text-right text-xs font-medium text-slate-400">{idx + 1}</span>
                  <div className="flex flex-wrap gap-2">
                    {jogo.map((num) => (
                      <span
                        key={num}
                        className={`w-10 h-10 md:w-12 md:h-12 flex items-center justify-center rounded-full bg-gradient-to-br text-white text-base md:text-lg font-bold shadow-sm ${
                          resultado?.fixos.includes(num) ? "from-amber-400 to-amber-500" : "from-emerald-500 to-emerald-600"
                        }`}
                      >
                        {formatar(num)}
                      </span>
                    ))}
                  </div>
                </li>
              ))}
            </ul>

            {resultado && resultado.fixos.length > 0 && (
              <p className="mt-3 text-xs text-slate-500">Em amarelo: seus números da sorte.</p>
            )}

            {resultado?.grupoDezenas && (
              <p className="mt-3 text-xs text-slate-500">
                Dezenas usadas ({grupoDoResultado}):{" "}
                <span className="font-medium text-slate-600">{resultado.grupoDezenas.map(formatar).join(" ")}</span>
              </p>
            )}
          </div>
        )}

        <p className="text-center text-sm text-slate-500">
          Os jogos vêm da sua API .NET, com dezenas entre <span className="font-medium">01</span> e{" "}
          <span className="font-medium">60</span>, e nenhum contém um resultado que já saiu
        </p>
      </div>

      <TabelaPrecos dezenasSelecionadas={dezenas} />
    </div>
  );
}
