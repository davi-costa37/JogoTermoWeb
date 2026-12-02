namespace TermoCSharp.Models;

public enum EstadoLetra
{
    Vazio,
    Digitando,
    Ausente,      // Cinza: letra não existe na palavra
    LugarErrado,  // Amarelo: letra existe, mas em outra posição
    Correta       // Verde: letra certa na posição certa
}

public class EstatisticasJogo
{
    public int PartidasJogadas { get; set; }
    public int Vitorias { get; set; }
    public int SequenciaAtual { get; set; }
    public int MelhorSequencia { get; set; }
    public int[] DistribuicaoTentativas { get; set; } = new int[6];

    public int PercentualVitorias =>
        PartidasJogadas == 0 ? 0 : (int)Math.Round((double)Vitorias / PartidasJogadas * 100);
}
