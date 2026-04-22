namespace Fig_Geom_C_MVC_JS_BOOTP.Models
{
    public interface IFiguraPiana
    {
        double this[int i] { get; set; }

        // Numero di dati necessari per definire la figura
        int NDati { get; }
        string Nome { get; }

        // Metodi per il calcolo di perimetro e area
        double CalcoloPerimetro();
        double CalcoloArea();
    }
}
