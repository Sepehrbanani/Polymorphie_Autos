namespace Polymorphie_Autos
{
    public class ElektroAuto : Auto
    {
        public override void Fahren()
        {
            Console.WriteLine("Das Elektroauto fährt leise mit Batteriestrom.");
        }
        public override void Hupen()
        {
            Console.WriteLine("Piep! Piep!");
        }
    }


}