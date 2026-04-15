namespace IS110_Obligatorisk_innlevering;


public class Bruker
{
    public string Navn { get; set; }
    public string Epost { get; set; }
    public string Brukernavn { get; set; } // Legger til Brukernavn & passord properties
    public string Passord { get; set; }

    public Bruker(string navn, string epost, string brukernavn, string passord)
    {
        Navn = navn;
        Epost = epost;
        Brukernavn = brukernavn;
        Passord = passord;
    }

    public bool SjekkPassord(string passord) //Bool verdi, hvis Passord er passord = true, returner resultatet. Vi gir Brukere.cs ansvaret for å håndtere denne delen i og med det er sitt eget data, og det er bedre å spørre bruker "Matcher passordet ditt dette?" istedet for "Matcher dette passordet?" til programmet (ProgramMeny).
    {
        return Passord == passord; 
    }

    public override string ToString() //Override: "Jeg erstatter standardversjonen med min egen.
        // Uten override får vi bare typenavn, med, så får vi tekst vi selv bestemmer.
        // ToString() Brukes når vi skriver ut et objekt. Eks: Console.WriteLine(bruker)
    {
        return $"Navn: {Navn}, E-post: {Epost}, Brukernavn: {Brukernavn}";
    }
}