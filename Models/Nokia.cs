namespace DesafioPOO.Models
{
    // TODO: Herdar da classe "Smartphone"
    public class Nokia : Smartphone
    {
        public Nokia(string numero, string modelo, string imei, int memoria) : base(numero, modelo, imei, memoria) {}

        public override int Memoria { get; set; }
        public override string Modelo { get; set; }
        public override string Imei { get; set; }
        // TODO: Sobrescrever o método "InstalarAplicativo"
        public override void InstalarAplicativo(string aplicativo)
        {
            Console.WriteLine($"O {aplicativo} foi instalado");
        }
    }
}