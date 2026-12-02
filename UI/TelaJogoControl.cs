using TermoCSharp.Models;
using TermoCSharp.Services;

namespace TermoCSharp.UI;

public class TelaJogoControl : UserControl
{
    private readonly JogoTermoService _service;
    private readonly Label[,] _celulas = new Label[6, 5];
    private readonly EstadoLetra[,] _estadosCelulas = new EstadoLetra[6, 5];
    private readonly Dictionary<char, Button> _botoesTeclado = new();
    private readonly Label _lblMensagem = new();
    private readonly System.Windows.Forms.Timer _timerMensagem = new() { Interval = 2400 };

    private int _colunaAtual;

    public event EventHandler? AoVoltarMenu;

    public TelaJogoControl(JogoTermoService service)
    {
        _service = service;
        Dock = DockStyle.Fill;
        BackColor = TemaTermo.FundoPrincipal;
        Font = new Font("Segoe UI", 10f);

        _timerMensagem.Tick += (_, _) =>
        {
            _lblMensagem.Visible = false;
            _timerMensagem.Stop();
        };

        MontarInterface();
        ResetarTabuleiroVisual();
    }

    public void IniciarNovoJogo()
    {
        _service.IniciarNovaPartida();
        ResetarTabuleiroVisual();
        ExibirAviso("Nova palavra sorteada! Boa sorte.");
    }

    public void ProcessarLetra(char letra)
    {
        if (_service.JogoFinalizado) return;
        letra = char.ToUpperInvariant(letra);
        if (letra < 'A' || letra > 'Z') return;

        if (_colunaAtual < 5)
        {
            int linha = _service.TentativaAtual;
            _celulas[linha, _colunaAtual].Text = letra.ToString();
            _estadosCelulas[linha, _colunaAtual] = EstadoLetra.Digitando;
            _celulas[linha, _colunaAtual].Invalidate();
            _colunaAtual++;
        }
    }

    public void ProcessarBackspace()
    {
        if (_service.JogoFinalizado) return;
        if (_colunaAtual > 0)
        {
            _colunaAtual--;
            int linha = _service.TentativaAtual;
            _celulas[linha, _colunaAtual].Text = string.Empty;
            _estadosCelulas[linha, _colunaAtual] = EstadoLetra.Vazio;
            _celulas[linha, _colunaAtual].Invalidate();
        }
    }

    public void ProcessarEnter()
    {
        if (_service.JogoFinalizado)
        {
            AbrirModalResultado();
            return;
        }

        if (_colunaAtual < 5)
        {
            ExibirAviso("Complete as 5 letras antes de enviar!");
            return;
        }

        int linha = _service.TentativaAtual;
        char[] chars = new char[5];
        for (int c = 0; c < 5; c++)
        {
            chars[c] = _celulas[linha, c].Text[0];
        }

        string palpite = new(chars);
        EstadoLetra[] avaliacao = _service.AvaliarTentativa(palpite);

        for (int c = 0; c < 5; c++)
        {
            _estadosCelulas[linha, c] = avaliacao[c];
            _celulas[linha, c].BackColor = TemaTermo.ObterCorEstado(avaliacao[c]);
            _celulas[linha, c].Invalidate();
        }

        AtualizarCoresTeclado();
        _colunaAtual = 0;

        if (_service.JogoFinalizado)
        {
            AbrirModalResultado();
        }
    }

    private void AbrirModalResultado()
    {
        using var modal = new ResultadoDialog(_service);
        var acao = modal.ShowDialog(FindForm());

        if (acao == DialogResult.Retry)
        {
            IniciarNovoJogo();
        }
        else if (acao == DialogResult.Abort)
        {
            AoVoltarMenu?.Invoke(this, EventArgs.Empty);
        }
    }

    private void ResetarTabuleiroVisual()
    {
        _colunaAtual = 0;
        for (int l = 0; l < 6; l++)
        {
            for (int c = 0; c < 5; c++)
            {
                _estadosCelulas[l, c] = EstadoLetra.Vazio;
                _celulas[l, c].Text = string.Empty;
                _celulas[l, c].BackColor = TemaTermo.FundoPrincipal;
                _celulas[l, c].Invalidate();
            }
        }

        foreach (var btn in _botoesTeclado.Values)
        {
            btn.BackColor = TemaTermo.CorTeclaPadrao;
        }
    }

    private void AtualizarCoresTeclado()
    {
        foreach (var (letra, estado) in _service.EstadoTeclado)
        {
            if (_botoesTeclado.TryGetValue(letra, out var btn))
            {
                btn.BackColor = TemaTermo.ObterCorEstado(estado);
            }
        }
    }

    private void ExibirAviso(string texto)
    {
        _lblMensagem.Text = texto;
        _lblMensagem.Visible = true;
        _timerMensagem.Stop();
        _timerMensagem.Start();
    }

    private void MontarInterface()
    {
        // 1. Barra Superior
        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = TemaTermo.FundoCard,
            Padding = new Padding(16, 0, 16, 0)
        };

        var btnMenu = CriarBotaoTopo("← Menu", 92);
        btnMenu.Location = new Point(16, 11);
        btnMenu.Click += (_, _) => AoVoltarMenu?.Invoke(this, EventArgs.Empty);

        var lblTitulo = new Label
        {
            Text = "TERMO",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16f, FontStyle.Bold),
            AutoSize = false,
            Size = new Size(180, 56),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var btnNovo = CriarBotaoTopo("↻ Nova", 86);
        btnNovo.Click += (_, _) => IniciarNovoJogo();

        var btnStats = CriarBotaoTopo("Estatísticas", 106);
        btnStats.Click += (_, _) =>
        {
            using var modal = new ResultadoDialog(_service, apenasVisualizarStats: true);
            modal.ShowDialog(FindForm());
        };

        topBar.Resize += (_, _) =>
        {
            lblTitulo.Location = new Point((topBar.Width - lblTitulo.Width) / 2, 0);
            btnStats.Location = new Point(topBar.Width - btnStats.Width - 16, 11);
            btnNovo.Location = new Point(btnStats.Left - btnNovo.Width - 8, 11);
        };

        topBar.Controls.Add(btnMenu);
        topBar.Controls.Add(lblTitulo);
        topBar.Controls.Add(btnNovo);
        topBar.Controls.Add(btnStats);

        // 2. Área Central (Aviso + Grade 6x5 + Teclado Virtual)
        var areaCentral = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = TemaTermo.FundoPrincipal
        };

        _lblMensagem.BackColor = Color.White;
        _lblMensagem.ForeColor = Color.FromArgb(18, 18, 19);
        _lblMensagem.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _lblMensagem.TextAlign = ContentAlignment.MiddleCenter;
        _lblMensagem.Size = new Size(310, 32);
        _lblMensagem.Visible = false;

        // Grade 6x5 (58px por bloco + 6px de espaçamento)
        const int tamanhoCelula = 58;
        const int espaco = 6;
        var painelGrade = new Panel
        {
            Size = new Size(5 * tamanhoCelula + 4 * espaco, 6 * tamanhoCelula + 5 * espaco),
            BackColor = TemaTermo.FundoPrincipal
        };

        for (int l = 0; l < 6; l++)
        {
            for (int c = 0; c < 5; c++)
            {
                int linhaIdx = l;
                int colIdx = c;
                var lbl = new Label
                {
                    Size = new Size(tamanhoCelula, tamanhoCelula),
                    Location = new Point(c * (tamanhoCelula + espaco), l * (tamanhoCelula + espaco)),
                    BackColor = TemaTermo.FundoPrincipal,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 21f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                lbl.Paint += (s, e) =>
                {
                    var estado = _estadosCelulas[linhaIdx, colIdx];
                    if (estado == EstadoLetra.Vazio || estado == EstadoLetra.Digitando)
                    {
                        Color corBorda = estado == EstadoLetra.Digitando
                            ? TemaTermo.BordaDigitando
                            : TemaTermo.BordaVazia;
                        using var pen = new Pen(corBorda, 2);
                        e.Graphics.DrawRectangle(pen, 1, 1, lbl.Width - 3, lbl.Height - 3);
                    }
                };

                _celulas[l, c] = lbl;
                painelGrade.Controls.Add(lbl);
            }
        }

        // Teclado Virtual QWERTY
        var painelTeclado = MontarTecladoVirtual();

        areaCentral.Resize += (_, _) =>
        {
            _lblMensagem.Location = new Point((areaCentral.Width - _lblMensagem.Width) / 2, 10);
            painelGrade.Location = new Point((areaCentral.Width - painelGrade.Width) / 2, 48);
            painelTeclado.Location = new Point(
                (areaCentral.Width - painelTeclado.Width) / 2,
                painelGrade.Bottom + 18);
        };

        areaCentral.Controls.Add(_lblMensagem);
        areaCentral.Controls.Add(painelGrade);
        areaCentral.Controls.Add(painelTeclado);

        Controls.Add(areaCentral);
        Controls.Add(topBar);
    }

    private Panel MontarTecladoVirtual()
    {
        var painel = new Panel
        {
            Size = new Size(560, 168),
            BackColor = TemaTermo.FundoPrincipal
        };

        string[] linhas =
        {
            "QWERTYUIOP",
            "ASDFGHJKL",
            "ZXCVBNM"
        };

        const int alturaTecla = 48;
        const int gap = 5;

        for (int r = 0; r < linhas.Length; r++)
        {
            string teclas = linhas[r];
            int larguraTecla = 46;
            int larguraTotal = teclas.Length * larguraTecla + (teclas.Length - 1) * gap;

            if (r == 2)
                larguraTotal += (76 + gap) + (56 + gap); // ENTER + BACKSPACE

            int xAtual = (painel.Width - larguraTotal) / 2;
            int yAtual = r * (alturaTecla + gap);

            if (r == 2)
            {
                var btnEnter = CriarTecla("ENTER", 76, alturaTecla, 9.5f);
                btnEnter.Location = new Point(xAtual, yAtual);
                btnEnter.Click += (_, _) => ProcessarEnter();
                painel.Controls.Add(btnEnter);
                xAtual += 76 + gap;
            }

            foreach (char ch in teclas)
            {
                char letraLocal = ch;
                var btn = CriarTecla(letraLocal.ToString(), larguraTecla, alturaTecla, 12f);
                btn.Location = new Point(xAtual, yAtual);
                btn.Click += (_, _) => ProcessarLetra(letraLocal);
                _botoesTeclado[letraLocal] = btn;
                painel.Controls.Add(btn);
                xAtual += larguraTecla + gap;
            }

            if (r == 2)
            {
                var btnBack = CriarTecla("⌫", 56, alturaTecla, 13f);
                btnBack.Location = new Point(xAtual, yAtual);
                btnBack.Click += (_, _) => ProcessarBackspace();
                painel.Controls.Add(btnBack);
            }
        }

        return painel;
    }

    private static Button CriarTecla(string texto, int largura, int altura, float fontSize)
    {
        var btn = new Button
        {
            Text = texto,
            Size = new Size(largura, altura),
            BackColor = TemaTermo.CorTeclaPadrao,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private static Button CriarBotaoTopo(string texto, int largura)
    {
        var btn = new Button
        {
            Text = texto,
            Size = new Size(largura, 34),
            BackColor = TemaTermo.CorTeclaPadrao,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
