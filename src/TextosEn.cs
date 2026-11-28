// Textos de la interfaz en inglés. Mismo orden de bloques que TextosEs.cs.
sealed class TextosEn : ITextos
{
    public string Lang => "en";

    // ---- Común
    public string ComunCancelar => "Cancel";
    public string ComunCerrar => "Close";
    public string ComunAbrir => "Open";
    public string ComunSi => "Yes";
    public string ComunNo => "No";

    // ---- Bandeja
    public string BandejaRetomar => "Resume capture";
    public string BandejaHistorial => "View history…";
    public string BandejaAbrirPortapapeles => "Open image from clipboard";
    public string BandejaPausar => "Pause detection";
    public string BandejaReanudar => "Resume detection";
    public string BandejaIniciarConWindows => "Start with Windows";
    public string BandejaAjustes => "Settings…";
    public string BandejaSugerencia => "Send a suggestion…";
    public string BandejaSalir => "Quit";
    public string BandejaEnPausa => " (paused)";
    public string BandejaActualizar => "Update Popete";

    // ---- Ajustes
    public string AjustesIdioma => "Language";
    public string AjustesIdiomaSistema => "Same as Windows";
    public string AjustesIdiomaEspanol => "Español";
    public string AjustesIdiomaIngles => "English";
    public string AjustesIdiomaNota => "Applies to windows you open from now on. Restart Popete to see it everywhere.";
    public string AjustesReiniciar => "Restart Popete";
}
