namespace Polymorphie_Autos
{
    public class Auto
    {
        public virtual void Fahren()
        {
            Console.WriteLine("Das Auto fährt mit einem unbekannten Antrieb.");
        }
        public virtual void Hupen()
        {
            Console.WriteLine("Hup! Hup!");
        }
    }
}