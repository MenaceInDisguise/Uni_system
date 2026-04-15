using System;
using System.Collections.Generic;
using System.Text;

namespace IS110_Obligatorisk_innlevering;

public enum Rolletype //*** "Enum" betyr "enumerate", dvs. nevne ting en etter en.
{
    Faglærer,
    Bibliotekar,
    Administrasjon
}
public class Ansatt : Bruker
{
    public int AnsattID { get; set; }
    public Rolletype Rolle { get; set; } //*** Erstatter "stilling" med "Rolletype som er "enumerate" (verdi) type
    public string Avdeling { get; set; }

    public Ansatt(int ansattId, string navn, string epost, string brukernavn, string passord, Rolletype rolle, string avdeling) : base(navn, epost, brukernavn, passord) //*** Lagt til nye parametre
    {
        AnsattID = ansattId;
        Rolle = rolle; //*** Stilling erstattet med Rolle = rolle;
        Avdeling = avdeling;
    }

    public bool ErFaglærer()
    {
        return Rolle == Rolletype.Faglærer;
    }

    public bool ErBibliotekar()
    {
        return Rolle == Rolletype.Bibliotekar;
    }

    public override string ToString()
    {
        return $"AnsattID: {AnsattID}, {base.ToString()}, Rolle: {Rolle}, Avdeling: {Avdeling}";
    }
}
