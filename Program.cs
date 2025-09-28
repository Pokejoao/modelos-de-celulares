using DesafioPOO.Models;

// TODO: Realizar os testes com as classes Nokia e Iphone
Nokia nokia = new Nokia("312312434", "NokiaCS3", "34234", 1000);
Iphone iphone = new Iphone("312312434", "iphone 7", "23213", 2000);

Console.WriteLine(nokia.Memoria);
Console.WriteLine(iphone.Modelo);

nokia.InstalarAplicativo("tiktok");
iphone.ReceberLigacao();