import { useState } from 'react';
import { RefreshCw } from 'lucide-react';

export default function App() {
  const [numbers, setNumbers] = useState<number[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function fetchFromApi() {
    setLoading(true);
    setError(null);

    try {
      const res = await fetch('https://localhost:7119/api/MegaSena/sortear', { method: 'GET' });

      if (!res.ok) {
        throw new Error(`Erro HTTP ${res.status}`);
      }

      const data = await res.json();

      if (!Array.isArray(data)) {
        throw new Error('Resposta inválida da API');
      }

      const parsed: number[] = data
        .map((v: any) => Number(v))
        .filter((n: number) => !Number.isNaN(n))
        .sort((a, b) => a - b);

      if (parsed.length !== 6) {
        setError('API retornou quantidade de números inesperada');
      }

      setNumbers(parsed);
    } catch (err: any) {
      console.error('Erro ao buscar números:', err);
      setError(err?.message ?? 'Erro ao chamar API');
      setNumbers([]);
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 to-slate-100 flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl shadow-xl p-8 md:p-12 max-w-2xl w-full">
        <div className="text-center mb-8">
          <h1 className="text-slate-800 mb-2">Gerador Mega Sena</h1>
          <p className="text-slate-600">Gere seus números de forma aleatória</p>
        </div>

        {numbers.length > 0 && (
          <div className="mb-8">
            <div className="grid grid-cols-3 md:grid-cols-6 gap-4 mb-6">
              {numbers.map((num, index) => (
                <div
                  key={index}
                  className="aspect-square bg-gradient-to-br from-emerald-500 to-emerald-600 rounded-xl flex items-center justify-center shadow-lg"
                >
                  <span className="text-white text-3xl md:text-4xl font-bold">
                    {num.toString().padStart(2, '0')}
                  </span>
                </div>
              ))}
            </div>
          </div>
        )}

        {error && (
          <div className="mb-4 text-center text-sm text-red-600">
            {error}
          </div>
        )}

        <button
          onClick={fetchFromApi}
          disabled={loading}
          className="w-full bg-slate-800 hover:bg-slate-900 text-white py-4 px-6 rounded-xl transition-colors duration-200 flex items-center justify-center gap-3 shadow-lg disabled:opacity-60"
        >
          <RefreshCw className="w-5 h-5" />
          <span>{loading ? 'Carregando...' : numbers.length > 0 ? 'Gerar Novos Números' : 'Gerar Números'}</span>
        </button>

        <p className="text-slate-500 text-sm text-center mt-6">
          Os números são obtidos da sua API .NET
        </p>
      </div>
    </div>
  );
}
