namespace Fig_Geom_C_MVC_JS_BOOTP.Models
{
    public class Cerchio : FiguraCurvilinea
    {
        public Cerchio(double raggio = 0) : base("Cerchio") { _dimensionali = new double[1] { raggio }; }
        public override double CalcoloPerimetro() => 2 * Math.PI * _dimensionali[0]; 
        public override double CalcoloArea() => Math.PI * Math.Pow(_dimensionali[0], 2); 
    }
}
