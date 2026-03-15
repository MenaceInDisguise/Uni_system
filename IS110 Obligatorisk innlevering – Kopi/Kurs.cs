using System;
using System.Collections.Generic;
using System.Text;

namespace IS110_Obligatorisk_innlevering;

public class Kurs
{
    public string Kode { get; set; }
    public string Navn { get; set; }
    public int Studiepoeng { get; set; }
    public int Maksplasser { get; set; }

    public List<Student> Deltakere { get; private set; }

    public Kurs(string kode, string navn, int studiepoeng, int maksplasser)
    {
        Kode = kode;
        Navn = navn;
        Studiepoeng = studiepoeng;
        Maksplasser = maksplasser;

        Deltakere = new List<Student>();
    }

    public bool HarLedigPlass()
    {
        return Deltakere.Count < Maksplasser;
    }

    public bool MeldPaStudent(Student student) //Student er allerede student, trenger ikke å melde seg på, returnerer false dersom sant.
    {
        if (student == null)
            return false;
        if (!HarLedigPlass())
            return false;
        foreach (var s in Deltakere)
        {
            if (s.StudentID == student.StudentID) //Sjekker om studenten allerede er påmeldt gjennom denne loopen (Dette skjer via tidligere satt StudentID)
                return false;
        }

        if (!student.Oppmelding(Kode)) //Vi oppdaterer listen til studenten; oversikt over kurs
            return false;

        Deltakere.Add(student); //Legger til listen (kurslisten)
        return true;
    }

    public bool MeldAvStudent(Student student)
    {
        if (student == null)
            return false;

        for (int i = 0; i < Deltakere.Count; i++)
        {
            if (Deltakere[i].StudentID == student.StudentID)
            {
                Deltakere.RemoveAt(i);
                student.MeldAvKurs(Kode);
                return true;
            }
        }

        return false;
    }

    public override string ToString()
    {
        return $"{Kode} - {Navn} ({Studiepoeng} sp) Plasser: {Deltakere.Count}/{Maksplasser}";
    }
}
