
/* Organiserer koden innen namespacen. */
namespace IS110_Obligatorisk_innlevering;

/* ABSTRACT:Definerer at den ikke skal lage "new bruker (...) direkte.Felles base for student & annsatt...
* vi vil ikke duplisere navn & epost.
* CLASS: "Jeg definerer en type/klasse. Oppskrift.
* PUBLIC: "Andre deler av programmet kan bruke denne klassen" */
public class Bruker
{
    public string Navn { get; set; }
    public string Epost { get; set; }

    public Bruker(string navn, string epost)// Protected: Kan IKKE skrive "new Bruker(...) utenfra.
    {
        Navn = navn;
        Epost = epost;
    }

    public override string ToString() //Override: "Jeg erstatter standardversjonen med min egen.
        // Uten override får vi bare typenavn, med, så får vi tekst vi selv bestemmer.
        // ToString() Brukes når vi skriver ut et objekt. Eks: Console.WriteLine(bruker)
    {
        return $"Navn: {Navn}, E-post: {Epost}";
    }
}