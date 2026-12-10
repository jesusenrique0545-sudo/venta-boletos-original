namespace venta_boletos

{
    static class Program
    {
        static void Main(string[] args)



        {
            // Crear instancias de los boletos
            ventaBoleto boletoGeneral = new BoletoGeneral(1, 300.00m);
            ventaBoleto boletoEstudiante = new BoletoEstudiante(2, 150.00m);
            ventaBoleto boletoVIP = new BoletoVIP(3, 1000.00m);
            

            List<ventaBoleto> boletos = new List<ventaBoleto>();
            boletos.Add(boletoGeneral);
            boletos.Add(boletoEstudiante);
            boletos.Add(boletoVIP);

            MostrarInformacionBoletos(boletos);
        }

        static void MostrarInformacionBoletos(List<ventaBoleto> boletos)
        {
            foreach (var boleto in boletos)
            {
                boleto.MostrarInformacion();

                Console.WriteLine($"Precio Final: {boleto.CalcularPrecioFinal():C}");
            }
        }
    }
}
                

        
    






