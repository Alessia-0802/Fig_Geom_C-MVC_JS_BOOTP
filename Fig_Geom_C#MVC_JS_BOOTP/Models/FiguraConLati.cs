namespace Fig_Geom_C_MVC_JS_BOOTP.Models
{
    public abstract class FiguraConLati : IFiguraPiana
    {
        protected double[] _lati;
        public string Nome { get; }
        public int NDati => _lati.Length;
        public double this[int i] { get => _lati[i]; set => _lati[i] = value; }
        protected FiguraConLati(string nome) { Nome = nome; }
        public abstract double CalcoloPerimetro();
        public abstract double CalcoloArea();
    }
}
