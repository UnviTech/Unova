using System.Resources;

namespace Unova.Contracts;

//Textos de Resources/Texts.resx en el idioma de la peticion. Los que no estan traducidos salen en español
public static class Texts
{
    private static readonly ResourceManager Resources = new("Unova.Contracts.Resources.Texts", typeof(Texts).Assembly);

    public static string Get(string code, params object?[] values)
    {
        var text = Resources.GetString(code) ?? code;

        return values.Length is 0 ? text : string.Format(text, values);
    }
}
