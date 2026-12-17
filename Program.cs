using Polymorphie_Autos;

List<Auto> autos = new List<Auto>();

autos.Add(new ElektroAuto());
autos.Add(new DieselAuto());

foreach (Auto auto in autos)
{
    auto.Fahren();
    auto.Hupen();
}