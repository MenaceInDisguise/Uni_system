using System;

namespace Uni_system;

public class Utvekslingsstudent : Student
{
    public string Hjemuniversitet { get; set; }
    public string Land { get; set; }
    public DateTime FraDato { get; set; }
    public DateTime TilDato { get; set; }

    public Utvekslingsstudent(
        int studentId,
        string navn
        string epost,
        string hjemuniversitet,
        string land
        DateTime fraDato,
        DateTime tilDato
        ) : base(studentId, navn, epost)
    {
        Hjemuniversitet = hjemuniversitet;
        Land = land;
        FraDato = fraDato;
        TilDato = tilDato;
    }

    public override string ToString()
    {
        return base.ToString()
            + $", Hjemuniversitet: {hjemuniversitet}, Land: {land}, Periode: {FraDato: yyyy-MM-dd} til {TilDato: yyyy-MM-dd}";
    }
}

