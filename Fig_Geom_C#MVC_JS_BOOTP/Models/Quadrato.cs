namespace Fig_Geom_C_MVC_JS_BOOTP.Models
{
    public class Quadrato : FiguraConLati
    {
        // Inizializza il lato del quadrato
        public Quadrato(double lato = 0) : base("Quadrato") { _lati = new double[1] { lato }; }
        
        public override double CalcoloPerimetro() => _lati[0] * 4; 
        public override double CalcoloArea() => _lati[0] * _lati[0]; 
    }
}
