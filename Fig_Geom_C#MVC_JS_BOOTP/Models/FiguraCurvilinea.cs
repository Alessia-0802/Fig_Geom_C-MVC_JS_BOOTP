namespace Fig_Geom_C_MVC_JS_BOOTP.Models
{
    public abstract class FiguraCurvilinea : IFiguraPiana
    {
        protected double[] _dimensionali;
        public string Nome { get; }
        public int NDati => _dimensionali.Length;
        public double this[int i] { get => _dimensionali[i]; set => _dimensionali[i] = value; }

        // Costruttore che accetta il nome della figura, da passare alle classi derivate
        public FiguraCurvilinea(string nome) { Nome = nome; }

        // I metodi per il calcolo di perimetro e area sono astratti, da implementare nelle classi derivate
        public abstract double CalcoloPerimetro();
        public abstract double CalcoloArea();
    }
}
