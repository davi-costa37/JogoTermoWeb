using TermoCSharp.Models;

namespace TermoCSharp.UI;

public static class TemaTermo
{
    public static readonly Color FundoPrincipal = Color.FromArgb(18, 18, 19);
    public static readonly Color FundoCard = Color.FromArgb(30, 30, 34);
    public static readonly Color BordaVazia = Color.FromArgb(58, 58, 60);
    public static readonly Color BordaDigitando = Color.FromArgb(140, 140, 145);

    public static readonly Color CorCorreta = Color.FromArgb(58, 163, 148);
    public static readonly Color CorLugarErrado = Color.FromArgb(211, 173, 105);
    public static readonly Color CorAusente = Color.FromArgb(49, 42, 44);
    public static readonly Color CorTeclaPadrao = Color.FromArgb(76, 67, 71);
    public static readonly Color TextoClaro = Color.White;
    public static readonly Color TextoSuave = Color.FromArgb(180, 180, 188);

    public static Color ObterCorEstado(EstadoLetra estado) => estado switch
    {
        EstadoLetra.Correta => CorCorreta,
        EstadoLetra.LugarErrado => CorLugarErrado,
        EstadoLetra.Ausente => CorAusente,
        _ => FundoPrincipal
    };
}
