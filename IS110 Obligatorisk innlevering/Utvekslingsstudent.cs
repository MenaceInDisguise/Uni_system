using System;

namespace IS110_Obligatorisk_innlevering;

public class Utvekslingsstudent : Student
{
    public string Hjemuniversitet { get; set; }
    public string Land { get; set; }
    public DateTime FraDato { get; set; }
    public DateTime TilDato { get; set; }

    public Utvekslingsstudent(
        int studentId,
        string navn,
        string epost,
        string brukernavn,
        string passord,
        string hjemuniversitet,
        string land,
        DateTime fraDato,
        DateTime tilDato
        ) : base(studentId, navn, epost, brukernavn, passord) //*** La til brukernavn og passord, verdier som blir sendt opp til Student, og videre til Bruker.
    {
        Hjemuniversitet = hjemuniversitet;
        Land = land;
        FraDato = fraDato;
        TilDato = tilDato;
    }

    public override string ToString()
    {
        return base.ToString() +
            $", Hjemuniversitet: {Hjemuniversitet}, Land: {Land}, Periode: {FraDato:yyyy-MM-dd} til {TilDato:yyyy-MM-dd}";
    }
}

