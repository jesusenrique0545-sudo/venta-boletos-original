namespace venta_boletos
{
    internal class BoletoGeneral : ventaBoleto
    {
        public BoletoGeneral(int numeroBoleto, decimal precio) : base(numeroBoleto, precio)
        {
        }
        public override decimal CalcularPrecioFinal()
        {
            return 300.00m;
        }
        public override string ObtenerTipoBoleto()
        {
            return "General";
        }
    }
}