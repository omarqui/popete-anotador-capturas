// Textos de la interfaz en español (los de siempre). Mismo orden de bloques que TextosEn.cs.
sealed class TextosEs : ITextos
{
    public string Lang => "es";

    // ---- Común
    public string ComunCancelar => "Cancelar";
    public string ComunCerrar => "Cerrar";
    public string ComunAbrir => "Abrir";
    public string ComunSi => "Sí";
    public string ComunNo => "No";

    // ---- Bandeja
    public string BandejaRetomar => "Retomar captura";
    public string BandejaHistorial => "Ver historial…";
    public string BandejaAbrirPortapapeles => "Abrir imagen del portapapeles";
    public string BandejaPausar => "Pausar detección";
    public string BandejaReanudar => "Reanudar detección";
    public string BandejaIniciarConWindows => "Iniciar con Windows";
    public string BandejaAjustes => "Ajustes…";
    public string BandejaSugerencia => "Enviar una sugerencia…";
    public string BandejaSalir => "Salir";
    public string BandejaEnPausa => " (en pausa)";
    public string BandejaActualizar => "Actualizar Popete";

    // ---- Ajustes
    public string AjustesIdioma => "Idioma";
    public string AjustesIdiomaSistema => "Como Windows";
    public string AjustesIdiomaEspanol => "Español";
    public string AjustesIdiomaIngles => "English";
    public string AjustesIdiomaNota => "Se aplica a las ventanas que abras desde ahora. Reinicia Popete para verlo en todo.";
    public string AjustesReiniciar => "Reiniciar Popete";
}
