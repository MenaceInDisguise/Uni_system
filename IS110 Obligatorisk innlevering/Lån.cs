using IS110_Obligatorisk_innlevering;
using System;
using System.Collections.Generic;
using System.Text;

namespace IS110_Obligatorisk_innlevering;

public class Lån
{
    public Bok Bok { get; set; }
    public Bruker Låner { get; set; }
    public DateTime UtlåntDato { get; set; }
    public bool Returnert { get; set; }
    public DateTime ReturnertDato { get; set; }

    public Lån(Bok bok, Bruker låner)
    {
        Bok = bok;
        Låner = låner;
        UtlåntDato = DateTime.Now;
        Returnert = false;
        ReturnertDato = DateTime.MinValue;
    }

    public void MarkertReturnert()
    {
        Returnert = true;
        ReturnertDato = DateTime.Now;
    }

    public override string ToString()
    {
        string status = Returnert ? $"Returnert: {ReturnertDato:yyyy-MM-dd}" : "Aktiv lån";
        return $"{status} | Bok: {Bok.Tittel} (ID {Bok.Id}) | Låner: {Låner.Navn}";
    }
}
