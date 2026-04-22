namespace Fig_Geom_C_MVC_JS_BOOTP.Models
{
    public class Pentagono : FiguraConLati
    {
        public Pentagono(double lato = 0) : base("Pentagono") { _lati = new double[1] { lato }; }
        public override double CalcoloPerimetro() => _lati[0] * 5;
        public override double CalcoloArea() => 1.720477 * Math.Pow(_lati[0], 2);
    }
}
