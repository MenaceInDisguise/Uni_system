using System;
using System.Collections.Generic;
using System.Text;

namespace IS110_Obligatorisk_innlevering;
public class Student : Bruker //Student arver (:) fra Bruker. Felles ting som "Navn" og "Epost"
{
    public int StudentID { get; set; }
    public List<string> Emnekoder { get; private set; } //Private set; fordi bare studenter kan endre på lista. | Properties
    public Dictionary<string, string> Karakterer { get; private set; } //***Nøkkelen er Kurskoden ("IS110"), Verdi er karakteren (f.eks. "B")

    public Student(int studentID, string navn, string epost, string brukernavn, string passord) : base(navn, epost, brukernavn, passord) //Konstruktør (lager student objekter) 
    {
        StudentID = studentID;
        Emnekoder = new List<string>();
        Karakterer = new Dictionary<string, string>();
    }

    public bool Oppmelding(string emnekode)
    {
        if (string.IsNullOrWhiteSpace(emnekode))
            return false;
        if (Emnekoder.Contains(emnekode))
            return false;

        Emnekoder.Add(emnekode);
        return true;
    }

    public bool MeldAvKurs(string emnekode)
    {
        return Emnekoder.Remove(emnekode);
    }

    public void SettKarakter(string emnekode, string karakter)
    {
        Karakterer[emnekode] = karakter;
    }

    public void VisKarakterer() // ***
    {
        if (Karakterer.Count == 0)
        {
            Console.WriteLine("Ingen karakterer registrert.");
            return;
        }

        Console.WriteLine("\n --- Dine Karakterer ---"); // ***Kjører en loop der vi blar opp en "Nøkkel" (i en ordbok: et ord) også får vi en verdi tilknyttet nøkkelen (i en ordbok: definisjon av ordet)
        foreach (var i in Karakterer)
        {
            Console.WriteLine($"{i.Key}: {i.Value}"); //*** "i" i dette tilfellet, i ordbok, er hele raden (et par, altså emnekode og karakteren). Tenk som i Excel. Hvor Nøkkel og Verdi er sine egne kolonner. 
        }
    }

    public override string ToString()
    {
        string emneTekst = Emnekoder.Count == 0 ? "Ingen emner" : string.Join(", ", Emnekoder);

        return $"StudentID = {StudentID}, {base.ToString()}, Kurs: {emneTekst}";
    }
}