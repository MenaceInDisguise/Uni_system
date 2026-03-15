using System;
using System.Collections.Generic;
using System.Text;

namespace IS110_Obligatorisk_innlevering;

public class Ansatt : Bruker
{
    public int AnsattID { get; set; }
    public string Stilling { get; set; }
    public string Avdeling { get; set; }

    public Ansatt(int ansattId, string navn, string epost, string stilling, string avdeling) : base(navn, epost)
    {
        AnsattID = ansattId;
        Stilling = stilling;
        Avdeling = avdeling;
    }

    public override string ToString()
    {
        return $"AnsattID: {AnsattID}, {base.ToString()}, Stilling: {Stilling}, Avdeling: {Avdeling}";
    }
}
