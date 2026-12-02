using System.Text.Json;
using TermoCSharp.Models;

namespace TermoCSharp.Services;

public class JogoTermoService
{
    private static readonly string[] BancoPalavras =
    {
        "AGORA", "AGUIA", "ALMAS", "AMIGO", "AMORA", "AMPLO", "ANDAR", "ANTES", "AREIA", "ARMAS",
        "ARROZ", "ASTRO", "ATOMO", "AUTOR", "AVEIA", "AZEDO", "BAIXO", "BANCO", "BARCO", "BARRO",
        "BOLOS", "BRACO", "BRAVO", "BREVE", "BRUXA", "BUSCA", "CACAU", "CAFES", "CAIXA", "CALMO",
        "CALOR", "CAMPO", "CANAL", "CANTO", "CARGA", "CARNE", "CARTA", "CERTO", "CHAVE", "CHEIO",
        "CHUVA", "CLARO", "COBRA", "COBRE", "COFRE", "COMUM", "CONDE", "CONTO", "CORDA", "CORPO",
        "CORRE", "COSTA", "CRAVO", "CURTO", "DADOS", "DANCA", "DENSO", "DENTE", "DIZER", "DOCES",
        "DUQUE", "EXATO", "FACIL", "FAZER", "FEIRA", "FELIZ", "FERRO", "FESTA", "FILME", "FINAL",
        "FIRME", "FOLHA", "FONTE", "FORCA", "FORTE", "FRASE", "FRUTA", "GARRA", "GATOS", "GERAL",
        "GLOBO", "GRAFO", "HEROI", "HONRA", "HORAS", "HOTEL", "IDEAL", "IDEIA", "JOGOS", "JOVEM",
        "JUSTO", "LANCA", "LAPIS", "LARGO", "LEGAL", "LEITE", "LENTO", "LESTE", "LETRA", "LIMAO",
        "LIMPO", "LINHA", "LISTA", "LIVRE", "LIVRO", "LOBOS", "LOCAL", "LONGO", "LUNAR", "LUZES",
        "MANGA", "MANHA", "MAPAS", "MARES", "MASSA", "MELAO", "MENTE", "MESMO", "METAL", "MILHO",
        "MINAS", "MONTE", "MORAL", "MORNO", "MUITO", "MUNDO", "MUSEU", "NARIZ", "NATAL", "NAVIO",
        "NINHO", "NOBRE", "NOITE", "NORTE", "NUNCA", "NUVEM", "OESTE", "OLHAR", "OMBRO", "ONDAS",
        "ONTEM", "ORDEM", "OUTRO", "PALCO", "PAPEL", "PEDRA", "PEITO", "PEIXE", "PERAS", "PERNA",
        "PIANO", "PILHA", "PLANO", "PODER", "POEMA", "PONTE", "PONTO", "PORTA", "POUCO", "PRACA",
        "PRAIA", "PRATA", "PRESO", "PRETO", "QUASE", "REINO", "REMOS", "RISCO", "RITMO", "ROCHA",
        "RUINA", "SABER", "SALTO", "SENHA", "SERIO", "SERRA", "SINAL", "SOLAR", "SONHO", "SORTE",
        "SUAVE", "SUCOS", "TANTO", "TARDE", "TEMPO", "TERMO", "TERRA", "TESTA", "TESTE", "TEXTO",
        "TIGRE", "TINTA", "TORRE", "TOTAL", "TRIGO", "UNICO", "URSOS", "VALOR", "VASTO", "VAZIO",
        "VELAS", "VELHO", "VENTO", "VERDE", "VERSO", "VETOR", "VIDAS", "VIDRO", "VILAO", "VIOLA",
        "VITAL", "VOCAL", "ZEBRA", "ZINCO", "ZONAS"
    };

    private readonly Random _rng = new();
    private readonly string _caminhoStats;
    private readonly Dictionary<char, EstadoLetra> _estadoTeclado = new();

    public string PalavraSecreta { get; private set; } = string.Empty;
    public int TentativaAtual { get; private set; }
    public bool JogoFinalizado { get; private set; }
    public bool Venceu { get; private set; }
    public EstatisticasJogo Estatisticas { get; private set; }

    public IReadOnlyDictionary<char, EstadoLetra> EstadoTeclado => _estadoTeclado;

    public JogoTermoService()
    {
        _caminhoStats = Path.Combine(AppContext.BaseDirectory, "estatisticas_termo.json");
        Estatisticas = CarregarEstatisticas();
        IniciarNovaPartida();
    }

    public void IniciarNovaPartida()
    {
        PalavraSecreta = BancoPalavras[_rng.Next(BancoPalavras.Length)];
        TentativaAtual = 0;
        JogoFinalizado = false;
        Venceu = false;
        _estadoTeclado.Clear();
    }

    public EstadoLetra[] AvaliarTentativa(string palpite)
    {
        palpite = palpite.Trim().ToUpperInvariant();
        if (palpite.Length != 5)
            throw new ArgumentException("A palavra precisa ter exatamente 5 letras.");

        var resultado = new EstadoLetra[5];
        var contagemRestante = new Dictionary<char, int>();

        foreach (char c in PalavraSecreta)
        {
            contagemRestante[c] = contagemRestante.GetValueOrDefault(c, 0) + 1;
        }

        // 1ª Passagem: letras exatas (Verde)
        for (int i = 0; i < 5; i++)
        {
            if (palpite[i] == PalavraSecreta[i])
            {
                resultado[i] = EstadoLetra.Correta;
                contagemRestante[palpite[i]]--;
            }
        }

        // 2ª Passagem: letras deslocadas (Amarelo) ou ausentes (Cinza)
        for (int i = 0; i < 5; i++)
        {
            if (resultado[i] == EstadoLetra.Correta)
                continue;

            char letra = palpite[i];
            if (contagemRestante.TryGetValue(letra, out int qtd) && qtd > 0)
            {
                resultado[i] = EstadoLetra.LugarErrado;
                contagemRestante[letra]--;
            }
            else
            {
                resultado[i] = EstadoLetra.Ausente;
            }
        }

        // Atualiza cores do teclado virtual mantendo a maior prioridade
        for (int i = 0; i < 5; i++)
        {
            AtualizarTecla(palpite[i], resultado[i]);
        }

        TentativaAtual++;

        if (palpite == PalavraSecreta)
        {
            JogoFinalizado = true;
            Venceu = true;
            RegistrarFimDeJogo(vitoria: true, tentativa: TentativaAtual);
        }
        else if (TentativaAtual >= 6)
        {
            JogoFinalizado = true;
            Venceu = false;
            RegistrarFimDeJogo(vitoria: false, tentativa: 6);
        }

        return resultado;
    }

    private void AtualizarTecla(char letra, EstadoLetra novoEstado)
    {
        if (!_estadoTeclado.TryGetValue(letra, out var estadoAtual))
        {
            _estadoTeclado[letra] = novoEstado;
            return;
        }

        if (novoEstado == EstadoLetra.Correta)
            _estadoTeclado[letra] = EstadoLetra.Correta;
        else if (novoEstado == EstadoLetra.LugarErrado && estadoAtual != EstadoLetra.Correta)
            _estadoTeclado[letra] = EstadoLetra.LugarErrado;
    }

    private void RegistrarFimDeJogo(bool vitoria, int tentativa)
    {
        Estatisticas.PartidasJogadas++;
        if (vitoria)
        {
            Estatisticas.Vitorias++;
            Estatisticas.SequenciaAtual++;
            if (Estatisticas.SequenciaAtual > Estatisticas.MelhorSequencia)
                Estatisticas.MelhorSequencia = Estatisticas.SequenciaAtual;

            if (tentativa >= 1 && tentativa <= 6)
                Estatisticas.DistribuicaoTentativas[tentativa - 1]++;
        }
        else
        {
            Estatisticas.SequenciaAtual = 0;
        }

        SalvarEstatisticas();
    }

    private EstatisticasJogo CarregarEstatisticas()
    {
        try
        {
            if (File.Exists(_caminhoStats))
            {
                string json = File.ReadAllText(_caminhoStats);
                return JsonSerializer.Deserialize<EstatisticasJogo>(json) ?? new EstatisticasJogo();
            }
        }
        catch
        {
            // Ignora erro de leitura e inicia zerado
        }
        return new EstatisticasJogo();
    }

    private void SalvarEstatisticas()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_caminhoStats, JsonSerializer.Serialize(Estatisticas, options));
        }
        catch
        {
            // Ignora falha de escrita em diretório protegido
        }
    }
}
