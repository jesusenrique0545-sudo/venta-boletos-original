namespace venta_boletos
{
    internal abstract class ventaBoleto
    {
        public int NumeroBoleto { get; private set; }
        public decimal Precio { get; protected set; }
        public ventaBoleto(int numeroBoleto, decimal precio)
        {
            NumeroBoleto = numeroBoleto;
            Precio = precio;
        }

        public abstract decimal CalcularPrecioFinal();
        public abstract string ObtenerTipoBoleto();
        public override string ToString()
        {
            return $"Número de Boleto: {NumeroBoleto}, Precio: {Precio:C}, Tipo: {ObtenerTipoBoleto()}";
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine(this.ToString());
        }
    }
}
