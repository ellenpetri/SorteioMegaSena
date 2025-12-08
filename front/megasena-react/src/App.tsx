import { useState } from "react";
import { RefreshCw } from "lucide-react";

export default function App() {
  const [numbers, setNumbers] = useState<number[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function fetchFromApi() {
    setLoading(true);
    setError(null);

    try {
      const res = await fetch("https://localhost:7119/api/MegaSena/sortear", { method: "GET" });
      if (!res.ok) throw new Error(`Erro HTTP ${res.status}`);
      const data = await res.json();
      if (!Array.isArray(data)) throw new Error("Resposta inválida da API");

      const parsed = data.map((v: any) => Number(v)).filter((n: number) => !Number.isNaN(n)).sort((a, b) => a - b);
      setNumbers(parsed);
      if (parsed.length !== 6) setError("Quantidade de números inesperada");
    } catch (err: any) {
      setError(err?.message ?? "Erro ao chamar API");
      setNumbers([]);
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 to-slate-100 flex items-center justify-center p-6">
      <div className="w-full max-w-3xl bg-white rounded-2xl shadow-2xl p-8 md:p-12">
        <div className="text-center mb-8">
          <h1 className="text-2xl md:text-3xl font-semibold text-slate-800">Gerador Mega Sena</h1>
          <p className="text-sm md:text-base text-slate-500 mt-2">Gere seus números de forma aleatória</p>
        </div>

        {numbers.length > 0 && (
          <div className="mb-8">
            <div className="flex justify-center">
              <div className="grid grid-cols-3 md:grid-cols-6 gap-4">
                {numbers.map((num, idx) => (
                  <div
                    key={idx}
                    className="w-20 h-20 md:w-24 md:h-24 rounded-xl flex items-center justify-center shadow-md transform transition-all duration-150 hover:-translate-y-1"
                  >
                    <div className="w-full h-full flex items-center justify-center rounded-xl bg-gradient-to-br from-emerald-500 to-emerald-600 text-white text-2xl md:text-3xl font-extrabold">
                      {num.toString().padStart(2, "0")}
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </div>
        )}

        {error && (
          <div className="mb-4 text-center">
            <span className="text-sm text-red-600">{error}</span>
          </div>
        )}

        <div className="mb-4">
          <button
            onClick={fetchFromApi}
            disabled={loading}
            className="w-full flex items-center justify-center gap-3 bg-slate-800 hover:bg-slate-900 text-white py-4 px-6 rounded-xl shadow-lg transition-colors disabled:opacity-60 disabled:cursor-not-allowed"
            aria-label="Gerar números"
          >
            <span className="flex items-center">
              <RefreshCw className="w-5 h-5" />
            </span>
            <span className="font-medium">{loading ? "Carregando..." : numbers.length > 0 ? "Gerar Novos Números" : "Gerar Números"}</span>
          </button>
        </div>

        <p className="text-center text-sm text-slate-500">
          Os números são obtidos da sua API .NET e gerados entre <span className="font-medium">01</span> e <span className="font-medium">60</span>
        </p>
      </div>
    </div>
  );
}
