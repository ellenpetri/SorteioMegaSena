import { useState } from "react";
import { Check, Copy, Minus, Plus, RefreshCw } from "lucide-react";

const API_URL = "https://localhost:7119/api/MegaSena/sortear";
const QUANTIDADE_MAXIMA = 50;

const MODOS = [
  { valor: "aleatorio", titulo: "Aleatório", descricao: "Qualquer dezena de 01 a 60" },
  { valor: "maisSorteadas", titulo: "Mais sorteadas", descricao: "Só as 20 dezenas que mais saíram" },
  { valor: "pares", titulo: "Pares frequentes", descricao: "Dezenas que mais saíram juntas" },
] as const;

type Modo = (typeof MODOS)[number]["valor"];

type RespostaSorteio = {
  jogos: number[][];
  dezenasMaisSorteadas: number[] | null;
};

const formatar = (n: number) => n.toString().padStart(2, "0");

const limitarQuantidade = (n: number) => Math.min(QUANTIDADE_MAXIMA, Math.max(1, n));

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

export default function App() {
  const [quantidadeTexto, setQuantidadeTexto] = useState("1");
  const [modo, setModo] = useState<Modo>("aleatorio");
  const [jogos, setJogos] = useState<number[][]>([]);
  const [dezenasMaisSorteadas, setDezenasMaisSorteadas] = useState<number[] | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [copiado, setCopiado] = useState(false);

  const quantidade = limitarQuantidade(parseInt(quantidadeTexto, 10) || 1);

  async function fetchFromApi() {
    setLoading(true);
    setError(null);
    setCopiado(false);
    setQuantidadeTexto(String(quantidade));

    try {
      const params = new URLSearchParams({
        quantidade: String(quantidade),
        modo,
      });
      const res = await fetch(`${API_URL}?${params}`);
      if (!res.ok) throw new Error((await res.text()) || `Erro HTTP ${res.status}`);

      const data: RespostaSorteio = await res.json();
      if (!Array.isArray(data?.jogos)) throw new Error("Resposta inválida da API");

      setJogos(data.jogos);
      setDezenasMaisSorteadas(data.dezenasMaisSorteadas);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Erro ao chamar API");
      setJogos([]);
      setDezenasMaisSorteadas(null);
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
    <div className="min-h-screen bg-gradient-to-br from-slate-50 to-slate-100 flex items-center justify-center p-6">
      <div className="w-full max-w-3xl bg-white rounded-2xl shadow-2xl p-8 md:p-12">
        <div className="text-center mb-8">
          <h1 className="text-2xl md:text-3xl font-semibold text-slate-800">Gerador Mega Sena</h1>
          <p className="text-sm md:text-base text-slate-500 mt-2">Gere jogos que ainda não foram sorteados</p>
        </div>

        <div className="space-y-4 mb-6">
          <div className="rounded-xl border border-slate-200 p-4 flex flex-wrap items-center justify-between gap-3">
            <label htmlFor="quantidade" className="text-sm font-medium text-slate-700">
              Quantidade de jogos
            </label>
            <div className="flex items-center gap-2">
              <button
                type="button"
                onClick={() => setQuantidadeTexto(String(limitarQuantidade(quantidade - 1)))}
                disabled={quantidade <= 1}
                className="w-10 h-10 flex items-center justify-center rounded-lg bg-slate-100 hover:bg-slate-200 text-slate-700 disabled:opacity-40"
                aria-label="Diminuir quantidade"
              >
                <Minus className="w-4 h-4" />
              </button>
              <input
                id="quantidade"
                type="text"
                inputMode="numeric"
                value={quantidadeTexto}
                onChange={(e) => setQuantidadeTexto(e.target.value.replace(/\D/g, "").slice(0, 2))}
                onBlur={() => setQuantidadeTexto(String(quantidade))}
                className="w-16 h-10 text-center rounded-lg border border-slate-300 text-slate-800 font-semibold focus:outline-none focus:ring-2 focus:ring-emerald-500"
              />
              <button
                type="button"
                onClick={() => setQuantidadeTexto(String(limitarQuantidade(quantidade + 1)))}
                disabled={quantidade >= QUANTIDADE_MAXIMA}
                className="w-10 h-10 flex items-center justify-center rounded-lg bg-slate-100 hover:bg-slate-200 text-slate-700 disabled:opacity-40"
                aria-label="Aumentar quantidade"
              >
                <Plus className="w-4 h-4" />
              </button>
              <span className="text-xs text-slate-400 ml-1">máx. {QUANTIDADE_MAXIMA}</span>
            </div>
          </div>

          <div>
            <span id="modo-label" className="block text-sm font-medium text-slate-700 mb-2">
              Como montar os jogos
            </span>
            <div role="radiogroup" aria-labelledby="modo-label" className="grid gap-3 md:grid-cols-3">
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
                    <span className="block text-xs text-slate-500 mt-1">{m.descricao}</span>
                  </button>
                );
              })}
            </div>
          </div>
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
                  <span className="w-8 text-right text-xs font-medium text-slate-400">{idx + 1}</span>
                  <div className="flex flex-wrap gap-2">
                    {jogo.map((num) => (
                      <span
                        key={num}
                        className="w-10 h-10 md:w-12 md:h-12 flex items-center justify-center rounded-full bg-gradient-to-br from-emerald-500 to-emerald-600 text-white text-base md:text-lg font-bold shadow-sm"
                      >
                        {formatar(num)}
                      </span>
                    ))}
                  </div>
                </li>
              ))}
            </ul>

            {dezenasMaisSorteadas && (
              <p className="mt-3 text-xs text-slate-500">
                Dezenas usadas ({dezenasMaisSorteadas.length} mais sorteadas):{" "}
                <span className="font-medium text-slate-600">{dezenasMaisSorteadas.map(formatar).join(" ")}</span>
              </p>
            )}
          </div>
        )}

        <p className="text-center text-sm text-slate-500">
          Os jogos vêm da sua API .NET, com dezenas entre <span className="font-medium">01</span> e{" "}
          <span className="font-medium">60</span>, sem repetir resultados já sorteados
        </p>
      </div>
    </div>
  );
}
