namespace Unova.Contracts;

//Los atributos de validacion solo admiten textos traducidos a traves de propiedades estaticas
public static class ValidationTexts
{
    public static string Required => Texts.Get("Validation.Required");
    public static string MaxLength => Texts.Get("Validation.MaxLength");
    public static string Email => Texts.Get("Validation.Email");
    public static string Select => Texts.Get("Validation.Select");
    public static string NotNegative => Texts.Get("Validation.NotNegative");
    public static string Positive => Texts.Get("Validation.Positive");
    public static string Page => Texts.Get("Validation.Page");
    public static string PageSize => Texts.Get("Validation.PageSize");
}
