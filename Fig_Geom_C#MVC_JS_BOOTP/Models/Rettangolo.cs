namespace Fig_Geom_C_MVC_JS_BOOTP.Models
{
    public class Rettangolo : FiguraConLati
    {
        // Costruttore che inizializza base e altezza, con valori di default a 0
        public Rettangolo(double b = 0, double h = 0) : base("Rettangolo") { _lati = new double[2] { b, h }; }
        
        public override double CalcoloPerimetro() => (_lati[0] + _lati[1]) * 2; 
        public override double CalcoloArea() => _lati[0] * _lati[1]; 
    }
}
