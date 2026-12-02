using TermoCSharp.Services;
using TermoCSharp.UI;

namespace TermoCSharp;

public class MainForm : Form
{
    private readonly JogoTermoService _service;
    private readonly TelaInicioControl _telaInicio;
    private readonly TelaJogoControl _telaJogo;

    public MainForm(JogoTermoService service)
    {
        _service = service;

        Text = "TERMO — C# Desktop";
        Size = new Size(680, 740);
        MinimumSize = new Size(620, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = TemaTermo.FundoPrincipal;

        _telaInicio = new TelaInicioControl(_service);
        _telaJogo = new TelaJogoControl(_service);

        _telaInicio.AoClicarJogar += (_, _) => MostrarTelaJogo();
        _telaJogo.AoVoltarMenu += (_, _) => MostrarTelaInicio();

        Controls.Add(_telaInicio);
        Controls.Add(_telaJogo);

        MostrarTelaInicio();
    }

    private void MostrarTelaInicio()
    {
        _telaInicio.AtualizarResumo();
        _telaJogo.Visible = false;
        _telaInicio.Visible = true;
        _telaInicio.BringToFront();
    }

    private void MostrarTelaJogo()
    {
        _telaInicio.Visible = false;
        _telaJogo.Visible = true;
        _telaJogo.BringToFront();
        _telaJogo.IniciarNovoJogo();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (!_telaJogo.Visible)
            return base.ProcessCmdKey(ref msg, keyData);

        if (keyData >= Keys.A && keyData <= Keys.Z)
        {
            char letra = (char)('A' + (keyData - Keys.A));
            _telaJogo.ProcessarLetra(letra);
            return true;
        }

        if (keyData == Keys.Back)
        {
            _telaJogo.ProcessarBackspace();
            return true;
        }

        if (keyData == Keys.Enter)
        {
            _telaJogo.ProcessarEnter();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}
