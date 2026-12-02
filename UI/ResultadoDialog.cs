using TermoCSharp.Services;

namespace TermoCSharp.UI;

public class ResultadoDialog : Form
{
    public ResultadoDialog(JogoTermoService service, bool apenasVisualizarStats = false)
    {
        Text = apenasVisualizarStats ? "Estatísticas" : "Fim de Partida";
        Size = new Size(440, apenasVisualizarStats ? 430 : 510);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = TemaTermo.FundoCard;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10f);

        int y = 20;

        if (!apenasVisualizarStats)
        {
            var lblStatus = new Label
            {
                Text = service.Venceu
                    ? $"PARABÉNS! ACERTOU EM {service.TentativaAtual}/6!"
                    : "QUE PENA! SUAS TENTATIVAS ACABARAM",
                ForeColor = service.Venceu ? TemaTermo.CorCorreta : TemaTermo.CorLugarErrado,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(400, 32),
                Location = new Point(12, y)
            };
            Controls.Add(lblStatus);
            y += 38;

            var lblPalavraInfo = new Label
            {
                Text = "A palavra secreta era:",
                ForeColor = TemaTermo.TextoSuave,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(400, 22),
                Location = new Point(12, y)
            };
            Controls.Add(lblPalavraInfo);
            y += 28;

            // Exibe a palavra secreta em 5 blocos verdes
            var painelPalavra = new FlowLayoutPanel
            {
                Size = new Size(260, 50),
                Location = new Point(88, y),
                WrapContents = false
            };

            foreach (char c in service.PalavraSecreta)
            {
                painelPalavra.Controls.Add(new Label
                {
                    Text = c.ToString(),
                    Size = new Size(44, 44),
                    BackColor = TemaTermo.CorCorreta,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(3, 0, 3, 0)
                });
            }
            Controls.Add(painelPalavra);
            y += 62;
        }

        // Estatísticas Gerais
        var stats = service.Estatisticas;
        var lblStatsTitulo = new Label
        {
            Text = "ESTATÍSTICAS",
            Font = new Font("Segoe UI", 11f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(400, 26),
            Location = new Point(12, y)
        };
        Controls.Add(lblStatsTitulo);
        y += 32;

        var painelNumeros = new TableLayoutPanel
        {
            ColumnCount = 4,
            RowCount = 2,
            Size = new Size(380, 66),
            Location = new Point(22, y)
        };
        for (int i = 0; i < 4; i++)
            painelNumeros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        AdicionarMetrica(painelNumeros, 0, stats.PartidasJogadas.ToString(), "Jogadas");
        AdicionarMetrica(painelNumeros, 1, $"{stats.PercentualVitorias}%", "Vitórias");
        AdicionarMetrica(painelNumeros, 2, stats.SequenciaAtual.ToString(), "Sequência");
        AdicionarMetrica(painelNumeros, 3, stats.MelhorSequencia.ToString(), "Recorde");
        Controls.Add(painelNumeros);
        y += 76;

        // Distribuição de Tentativas (1 a 6)
        var lblDist = new Label
        {
            Text = "DISTRIBUIÇÃO DE TENTATIVAS",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = TemaTermo.TextoSuave,
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(400, 24),
            Location = new Point(12, y)
        };
        Controls.Add(lblDist);
        y += 28;

        int maxValor = Math.Max(1, stats.DistribuicaoTentativas.Max());
        for (int i = 0; i < 6; i++)
        {
            int qtd = stats.DistribuicaoTentativas[i];
            bool destaque = !apenasVisualizarStats && service.Venceu && service.TentativaAtual == (i + 1);

            var lblNum = new Label
            {
                Text = (i + 1).ToString(),
                Size = new Size(22, 22),
                Location = new Point(36, y),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            int larguraBarra = Math.Max(26, (int)((double)qtd / maxValor * 310));
            var barra = new Label
            {
                Text = $"{qtd} ",
                Size = new Size(larguraBarra, 22),
                Location = new Point(64, y),
                BackColor = destaque ? TemaTermo.CorCorreta : TemaTermo.CorTeclaPadrao,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight
            };

            Controls.Add(lblNum);
            Controls.Add(barra);
            y += 26;
        }

        y += 14;

        // Botões de Ação
        if (!apenasVisualizarStats)
        {
            var btnNovoJogo = new Button
            {
                Text = "Jogar Novamente",
                Size = new Size(180, 42),
                Location = new Point(24, y),
                BackColor = TemaTermo.CorCorreta,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnNovoJogo.FlatAppearance.BorderSize = 0;
            btnNovoJogo.Click += (_, _) =>
            {
                DialogResult = DialogResult.Retry;
                Close();
            };

            var btnMenu = new Button
            {
                Text = "Tela Inicial",
                Size = new Size(180, 42),
                Location = new Point(216, y),
                BackColor = TemaTermo.CorTeclaPadrao,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.Click += (_, _) =>
            {
                DialogResult = DialogResult.Abort;
                Close();
            };

            Controls.Add(btnNovoJogo);
            Controls.Add(btnMenu);
        }
        else
        {
            var btnFechar = new Button
            {
                Text = "Voltar ao Jogo",
                Size = new Size(200, 40),
                Location = new Point(112, y),
                BackColor = TemaTermo.CorCorreta,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnFechar.FlatAppearance.BorderSize = 0;
            btnFechar.Click += (_, _) => Close();
            Controls.Add(btnFechar);
        }
    }

    private static void AdicionarMetrica(TableLayoutPanel tabela, int col, string valor, string rotulo)
    {
        var lblVal = new Label
        {
            Text = valor,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        var lblRot = new Label
        {
            Text = rotulo,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = TemaTermo.TextoSuave,
            TextAlign = ContentAlignment.TopCenter
        };
        tabela.Controls.Add(lblVal, col, 0);
        tabela.Controls.Add(lblRot, col, 1);
    }
}
