using System;
using System.Collections.Generic;
using System.Text;

namespace is110_obligatorisk_innlevering;

public class Bok
{
    public int Id { get; set; }
    public string Tittel { get; set; }
    public string Forfatter { get; set; }
    public int År { get; set; }
    public int Kopier { get; set; }
    public int AntallUtlånt { get; set; }

    public Bok(int id, string tittel, string forfatter, int år, int kopier)
    {
        Id = id;
        Tittel = tittel;
        Forfatter = forfatter;
        År = år;
        Kopier = kopier;
        AntallUtlånt = 0;
    }

    public int Tilgjengelig()
    {
        return Kopier - AntallUtlånt;
    }
    
    public bool KanLånesUt()
    {
        return Tilgjengelig() > 0;
    }

    public bool LånUt()
    {
        if (!KanLånesUt())
            return false;

        AntallUtlånt++;
        return true;
    }

    public bool Returner()
    {
        if (AntallUtlånt <= 0)
            return false;
        AntallUtlånt--;
        return true;
    }

    public override string ToString()
    {
        return $"\nID: {Id} : {Tittel} \n {Forfatter} ({År}) \n\n Tilgjengelig: {Tilgjengelig()} \n Antall bøker finnes: {Kopier}";
    }
}
