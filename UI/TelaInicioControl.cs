using TermoCSharp.Models;
using TermoCSharp.Services;

namespace TermoCSharp.UI;

public class TelaInicioControl : UserControl
{
    private readonly JogoTermoService _service;
    private readonly Label _lblResumoStats = new();

    public event EventHandler? AoClicarJogar;

    public TelaInicioControl(JogoTermoService service)
    {
        _service = service;
        Dock = DockStyle.Fill;
        BackColor = TemaTermo.FundoPrincipal;
        Font = new Font("Segoe UI", 10f);

        MontarTela();
        AtualizarResumo();
    }

    public void AtualizarResumo()
    {
        var s = _service.Estatisticas;
        _lblResumoStats.Text = $"Partidas: {s.PartidasJogadas}   •   Vitórias: {s.PercentualVitorias}%   •   Sequência Atual: {s.SequenciaAtual}";
    }

    private void MontarTela()
    {
        var container = new Panel
        {
            Size = new Size(520, 560),
            BackColor = TemaTermo.FundoPrincipal
        };

        // Centraliza o container dinamicamente
        Resize += (_, _) =>
        {
            container.Location = new Point(
                Math.Max(10, (Width - container.Width) / 2),
                Math.Max(10, (Height - container.Height) / 2));
        };

        // 1. Logo com blocos coloridos [T][E][R][M][O]
        var painelLogo = new FlowLayoutPanel
        {
            Size = new Size(340, 66),
            Location = new Point(90, 15),
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };

        (char letra, EstadoLetra estado)[] logoLetras =
        {
            ('T', EstadoLetra.Correta),
            ('E', EstadoLetra.LugarErrado),
            ('R', EstadoLetra.Ausente),
            ('M', EstadoLetra.Correta),
            ('O', EstadoLetra.LugarErrado)
        };

        foreach (var (letra, estado) in logoLetras)
        {
            painelLogo.Controls.Add(CriarMiniBloco(letra, estado, 58));
        }

        var lblSubtitulo = new Label
        {
            Text = "Descubra a palavra secreta de 5 letras em até 6 tentativas.",
            ForeColor = TemaTermo.TextoSuave,
            Font = new Font("Segoe UI", 10.5f),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(500, 30),
            Location = new Point(10, 92)
        };

        // 2. Card de Regras Visuais
        var cardRegras = new Panel
        {
            Size = new Size(480, 275),
            Location = new Point(20, 135),
            BackColor = TemaTermo.FundoCard,
            Padding = new Padding(18)
        };

        var lblTituloRegras = new Label
        {
            Text = "COMO JOGAR",
            ForeColor = TemaTermo.TextoClaro,
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(18, 14)
        };
        cardRegras.Controls.Add(lblTituloRegras);

        AdicionarExemploRegra(cardRegras, 48, 'T', EstadoLetra.Correta,
            "VERDE: A letra faz parte da palavra e está na posição certa.");
        AdicionarExemploRegra(cardRegras, 118, 'E', EstadoLetra.LugarErrado,
            "AMARELO: A letra faz parte da palavra, mas em outra posição.");
        AdicionarExemploRegra(cardRegras, 188, 'O', EstadoLetra.Ausente,
            "CINZA: A letra não existe em nenhuma posição da palavra.");

        // 3. Botão Jogar
        var btnJogar = new Button
        {
            Text = "JOGAR AGORA",
            Size = new Size(260, 52),
            Location = new Point(130, 432),
            BackColor = TemaTermo.CorCorreta,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btnJogar.FlatAppearance.BorderSize = 0;
        btnJogar.Click += (_, _) => AoClicarJogar?.Invoke(this, EventArgs.Empty);

        // 4. Resumo rápido de estatísticas
        _lblResumoStats.ForeColor = TemaTermo.TextoSuave;
        _lblResumoStats.Font = new Font("Segoe UI", 9.5f);
        _lblResumoStats.TextAlign = ContentAlignment.MiddleCenter;
        _lblResumoStats.Size = new Size(500, 28);
        _lblResumoStats.Location = new Point(10, 502);

        container.Controls.Add(painelLogo);
        container.Controls.Add(lblSubtitulo);
        container.Controls.Add(cardRegras);
        container.Controls.Add(btnJogar);
        container.Controls.Add(_lblResumoStats);

        Controls.Add(container);
    }

    private static void AdicionarExemploRegra(Panel pai, int top, char letra, EstadoLetra estado, string descricao)
    {
        var bloco = CriarMiniBloco(letra, estado, 46);
        bloco.Location = new Point(18, top);

        var lbl = new Label
        {
            Text = descricao,
            ForeColor = TemaTermo.TextoClaro,
            Font = new Font("Segoe UI", 9.5f),
            Size = new Size(375, 48),
            Location = new Point(76, top),
            TextAlign = ContentAlignment.MiddleLeft
        };

        pai.Controls.Add(bloco);
        pai.Controls.Add(lbl);
    }

    private static Label CriarMiniBloco(char letra, EstadoLetra estado, int tamanho)
    {
        return new Label
        {
            Text = letra.ToString(),
            Size = new Size(tamanho, tamanho),
            BackColor = TemaTermo.ObterCorEstado(estado),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", tamanho * 0.42f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Margin = new Padding(4, 0, 4, 0)
        };
    }
}
