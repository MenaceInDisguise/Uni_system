using is110_obligatorisk_innlevering;
using System;
using System.Collections.Generic;

namespace IS110_Obligatorisk_innlevering;

class Program
{
    static void Main() //Programmet starter HER
    {
        var kursRegisteret = new KursRegisteret(); //Skaper kursregister

        var studenter = new List<Student> // Skaper studentregister/liste
        {
            new Student(1001, "Andreas Hemsort", "Andhem@uia.no"),
            new Student(1002, "Thomas Holmsød", "Thohom@uia.no"),
            new Utvekslingsstudent(1003, "Kate Smith", "Katsmi@uia.no", "HAR", "USA",
                new DateTime(2026, 1, 15), new DateTime(2026, 5, 30))
        };

        var bibliotek = new Bibliotek(); //Liste med bøker i biblioteket
        bibliotek.RegistrerBok(1, "Hello World and other lies we tell beginners", "Linda Martins", 2020, 10);
        bibliotek.RegistrerBok(2, "Git Push and break everything", "Christopher Mergeconflict", 2025, 10);
        bibliotek.RegistrerBok(3, "Koden virket igår", "Per Variabelsen", 2018, 10);
        bibliotek.RegistrerBok(4, "Det fungerte igår - en biografi", "Lars Nullpeker", 2022, 10);
        bibliotek.RegistrerBok(5, "48 laws of vibe coding", "Robert Reed", 2026, 10);
        bibliotek.RegistrerBok(6, "Stack overflow reddet karrieren min", "Ole Debugsen", 2022, 10);
        bibliotek.RegistrerBok(7, "LinkedIN Lunatics - how to avoid them (or beceome one)", "Chad Synergy", 2024, 10);
        bibliotek.RegistrerBok(8, "Today I Cried in the bathroom. Here's what it taught me about C#", "Bate Bat", 2025, 10);
        bibliotek.RegistrerBok(9, "Here is how to write 1000 words without saying anything", "Anthony Corporate", 2023, 10);

        var ansatt = new List<Ansatt>
        {
            new Ansatt(3001, "Freya Bibliotekar", "Freya@uia.no", "Bibliotekar", "Bibliotek"),
            new Ansatt(3002, "Emil Stormann", "Emil@uia.no", "Bok Mann", "Bibliotek"),
            new Ansatt(3003, "Adis Madisen", "Adis@uia.no", "Bibliotek klovn", "Bibliotek")
        };


        bool konsoll = true;

        while (konsoll) //Starter en loop med 10 valg
        {
            Console.WriteLine("\n--- MENY ---");
            Console.WriteLine("[1] Opprett Kurs");
            Console.WriteLine("[2] Meld student til/fra kurs");
            Console.WriteLine("[3] Print kurs og deltakere");
            Console.WriteLine("[4] Søk på kurs");
            Console.WriteLine("[5] Søk på bok");
            Console.WriteLine("[6] Lån bok");
            Console.WriteLine("[7] Returner bok");
            Console.WriteLine("[8] Registrer bok");
            Console.WriteLine("[9] Vis alle bøker på lager");
            Console.WriteLine("[0] Avslutt");

            Console.Write("Velg: ");
            string valg = Console.ReadLine();

            switch (valg)
            {
                case "1":
                    MenyOpprettKurs(kursRegisteret);
                    break;

                case "2":
                    MenyMeldStudentTilFraKurs(kursRegisteret, studenter);
                    break;

                case "3":
                    MenyPrintKursOgDeltakere(kursRegisteret);
                    break;

                case "4":
                    MenySøkPåKurs(kursRegisteret);
                    break;

                case "5":
                    MenySøkPåBok(bibliotek);
                    break;

                case "6":
                    MenyLånBok(bibliotek, studenter, ansatt);
                    break;

                case "7":
                    MenyReturnertBok(bibliotek);
                    break;

                case "8":
                    MenyRegistrerBok(bibliotek);
                    break;

                case "9":
                    bibliotek.SkrivUtAlleBøker();
                    break;

                case "0":
                    konsoll = false;
                    break;

                default:
                    Console.WriteLine("Ugyldig valg");
                    break;
            }
        }
    }

    static void MenyOpprettKurs(KursRegisteret kursRegisteret) //Ber om relevant info for studie oppretting. 
    {
        Console.Write("Kurskode: ");
        string kode = Console.ReadLine();

        Console.Write("Navn: ");
        string navn = Console.ReadLine();

        int sp = LesInt("Studiepoeng (tall): ");
        int maks = LesInt("Maks plasser (tall): ");

        bool ok = kursRegisteret.OpprettKurs(kode, navn, sp, maks); //Kaller på kursRegisteret.OpprettKurs
        Console.WriteLine(ok ? "Kurs opprettet." : "Kunne ikke opprette kurs (tomt eller duplikat funnet)."); //Ternary operator (if statement)
    }

    static void MenyMeldStudentTilFraKurs(KursRegisteret kursRegisteret, List<Student> studenter) //Oppmelding og framelding
    {
        Console.WriteLine("[1] Meld PÅ");
        Console.WriteLine("[2] Meld AV");
        Console.Write("Velg: ");
        string valg = Console.ReadLine();

        int studentID = LesInt("StudentID: ");

        Console.Write("Kurskode: ");
        string kurskode = Console.ReadLine();

        Student student = FinnStudent(studenter, studentID);
        if (student == null)
        {
            Console.WriteLine("Fant ikke student");
            return;
        }

        Kurs kurs = kursRegisteret.FinnKurs(kurskode);
        if (kurs == null)
        {
            Console.WriteLine("Fant ikke kurs.");
            return;
        }

        if (valg == "1")
        {
            bool ok = kurs.MeldPaStudent(student);
            Console.WriteLine(ok ? "Student meldt på" : "Kunne ikke melde på (fullt eller allerede meldt på).");
        }
        else if (valg == "2")
        {
            bool ok = kurs.MeldAvStudent(student);
            Console.WriteLine(ok ? "Student meldt av" : "Kunne ikke melde av (student ikke funnet i kurset).");
        }
        else
        {
            Console.WriteLine("Ugyldig valg.");
        }
    }

    static void MenyPrintKursOgDeltakere(KursRegisteret kursRegisteret)
    {
        if (kursRegisteret.KursListe.Count == 0)
        {
            Console.WriteLine("Ingen kurs registrert");
            return;
        }

        foreach (var kurs in kursRegisteret.KursListe)
        {
            Console.WriteLine("\n" + kurs.ToString());

            if (kurs.Deltakere.Count == 0)
            {
                Console.WriteLine("  Ingen deltakere.");
            }
            else
            {
                foreach (var s in kurs.Deltakere)
                {
                    Console.WriteLine($"  - {s.StudentID}: {s.Navn}");
                }
            }
        }
    }

    static void MenySøkPåKurs(KursRegisteret kursRegisteret)
    {
        Console.Write("Søk på kurs via kode eller navn: ");
        string søk = Console.ReadLine();

        // NB: Må matche navnet i KursRegisteret-klassen din (SøkKurs eller SokKurs)
        List<Kurs> treff = kursRegisteret.SøkKurs(søk);

        if (treff.Count == 0)
        {
            Console.WriteLine("Ingen treff");
            return;
        }

        Console.WriteLine("Treff:");
        foreach (var k in treff)
        {
            Console.WriteLine(" - " + k.ToString());
        }
    }

    static void MenySøkPåBok(Bibliotek bibliotek)
    {
        System.Console.Write("Søk (tittel/forfatter eller ID");
        string input = System.Console.ReadLine();

        int id;
        if (int.TryParse(input, out id)) // Vi gjør tekst om til tall ved "TryParse".
        {
            Bok bok = bibliotek.FinnBok(id);
            System.Console.WriteLine(bok == null ? "Fant ingen bok" : bok.ToString());
            return;
        }

        var treff = bibliotek.SøkBok(input);
        if (treff.Count == 0)
        {
            System.Console.WriteLine("Ingen treff.");
            return;
        }

        foreach (var b in treff)
            System.Console.WriteLine(b.ToString());
    }

    static void MenyRegistrerBok(Bibliotek bibliotek)
    {
        int id = LesInt("ID: ");
        System.Console.Write("Tittel: ");
        string tittel = System.Console.ReadLine();

        System.Console.Write("Forfatter: ");
        string forfatter = System.Console.ReadLine();

        int år = LesInt("År: ");
        int antall = LesInt("Antall eksemplarer: ");

        bool ok = bibliotek.RegistrerBok(id, tittel, forfatter, år, antall);
        System.Console.WriteLine(ok ? "Bok registrert/oppdatert." : "Kunne ikke registrere bok.");
    }

    static void MenyLånBok(Bibliotek bibliotek, List<Student> studenter, List<Ansatt> ansatt)
    {
        int bokId = LesInt("Bok-ID: ");
        Bruker låner = VelgLåner(studenter, ansatt);

        if (låner == null)
        {
            System.Console.WriteLine("Fant ikke låner.");
            return;
        }

        bool ok = bibliotek.LånBok(bokId, låner);
        System.Console.WriteLine(ok ? "Bok utlånt." : "Kunne ikke låne ut (finnes ikke / ikke tilgjengelig).");

        System.Console.WriteLine("Aktive lån:");
        bibliotek.AktiveLån();
    }

    static void MenyReturnertBok(Bibliotek bibliotek)
    {
        int bokId = LesInt("Bok-ID som returneres: ");

        bool ok = bibliotek.ReturnerBok(bokId);
        System.Console.WriteLine(ok ? "Bok returnert." : "Kunne ikke returnere (ingen aktivt lån funnet).");

        System.Console.WriteLine("Aktive lån:");
        bibliotek.AktiveLån();
    }

    static Bruker VelgLåner(List<Student> studenter, List<Ansatt> ansatt)
    {
        System.Console.WriteLine("[1] Student");
        System.Console.WriteLine("[2] Ansatt");
        System.Console.Write("Velg låner-type: ");
        string valg = System.Console.ReadLine();

        if (valg == "1")
        {
            int id = LesInt("StudentID: ");
            foreach (var s in studenter)
                if (s.StudentID == id) return s;
        }
        else if (valg == "2")
        {
            int id = LesInt("AnsattID: ");
            foreach (var a in ansatt)
                if (a.AnsattID == id) return a;
        }

        return null;
    }

    static Student FinnStudent(List<Student> studenter, int studentId)
    {
        foreach (var s in studenter)
        {
            if (s.StudentID == studentId)
                return s;
        }
        return null;
    }

    static int LesInt(string tekst)
    {
        while (true)
        {
            Console.Write(tekst);
            string input = Console.ReadLine();

            int tall;
            if (int.TryParse(input, out tall))
                return tall;

            Console.WriteLine("Skriv et gyldig tall.");
        }
    }
}