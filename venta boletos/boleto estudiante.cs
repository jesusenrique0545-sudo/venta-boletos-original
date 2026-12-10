namespace venta_boletos
{
    internal class BoletoEstudiante : ventaBoleto
    {
        public BoletoEstudiante(int numeroBoleto, decimal precio) : base(numeroBoleto, precio)
        {
        }
        public override decimal CalcularPrecioFinal()
        {
            return  150.00m;
        }
        public override string ObtenerTipoBoleto()
        {
            return "Estudiante";
        }
    }
}