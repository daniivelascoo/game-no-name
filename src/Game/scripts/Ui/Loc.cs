using System.Globalization;
using Godot;

namespace LaUltimaLlama.Game.Ui;

/// <summary>
/// Textos del juego en el idioma elegido (GDD §15). Todo texto visible sale de una clave de
/// <c>res://i18n/&lt;idioma&gt;.po</c>; aquí no hay frases. Los datos del dominio (nombres de enemigos,
/// habilidades, salas, errores…) ya son claves, así que también pasan por <see cref="T(string)"/>.
/// </summary>
public static class Loc
{
    public static readonly string[] Languages = ["es", "en", "pt", "fr"];

    public static string Language => TranslationServer.GetLocale()[..2];

    /// <summary>Idioma del sistema si es uno de los cuatro; si no, inglés. <c>--lang=xx</c> lo fuerza (pruebas).</summary>
    public static void Init()
    {
        var forced = OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--lang="))?["--lang=".Length..];
        Use(forced ?? OS.GetLocaleLanguage());
    }

    public static void Use(string language) =>
        TranslationServer.SetLocale(Languages.Contains(language) ? language : "en");

    /// <summary>Texto de una clave. Si la clave no existe, devuelve la clave tal cual (se ve enseguida).</summary>
    public static string T(string key) => key.Length == 0 ? "" : TranslationServer.Translate(key).ToString();

    public static string T(string key, params object[] args) =>
        string.Format(CultureInfo.GetCultureInfo(Language), T(key), args);
}
