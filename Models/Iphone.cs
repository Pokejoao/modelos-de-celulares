namespace DesafioPOO.Models
{
    // TODO: Herdar da classe "Smartphone"
    public class Iphone : Smartphone
    {
        public Iphone(string numero, string modelo, string imei, int memoria) : base(numero, modelo, imei, memoria) { }

        public override string Modelo { get; set; }
        public override string Imei { get; set; }
        public override int Memoria { get; set; }
        // TODO: Sobrescrever o método "InstalarAplicativo"

        public override void InstalarAplicativo(string nomeAplicativo)
        {
            Console.WriteLine($"Baixando {nomeAplicativo}");
        }
    }
}