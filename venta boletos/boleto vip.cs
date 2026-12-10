namespace venta_boletos
{
    internal class BoletoVIP : ventaBoleto
    {
        public BoletoVIP(int numeroBoleto, decimal precio) : base(numeroBoleto, precio)
        {
        }
        public override decimal CalcularPrecioFinal()
        {
            return 1000.00m;
        }
        public override string ObtenerTipoBoleto()
        {
            return "VIP";
        }
    }
}