using System;
using System.Collections.Generic;

namespace IS110_Obligatorisk_innlevering;

class Program
{
    static void Main()
    {
        // -- Oppsett av systemet -----------------------
        var kursRegisteret = new KursRegisteret();
        var bibliotek = new Bibliotek();
        var register = new Brukerregister();

        //-- Studenter --------
        register.RegistrerStudent(1001, "Andreas Hemsort", "andhem@uia.no", "andreas", "passord123");
        register.RegistrerStudent(1002, "Thomas Holmsød", "thohom@uia.no", "thomas", "passord123");
        register.RegistrerUtvekslingsstudent(2001, "Kate Smith", "katsmi@uia.no", "kate", "passord123", "Stanford", "USA",
            new DateTime(2025, 8, 14),
            new DateTime(2026, 5, 30));

        //-- Ansatte --------
        register.RegistrerAnsatt(3001, "Freya Bibliotekar", "freya@uia.no", "freya", "passord123", Rolletype.Bibliotekar, "Bibliotek");
        register.RegistrerAnsatt(3002, "Emil Faglærer", "emil@uia.no", "emil", "passord123", Rolletype.Faglærer, "IT");

        //-- Bøker ----------------
        bibliotek.RegistrerBok(1, "Hello World and other lies we tell beginners", "Linda Martins", 2020, 10);
        bibliotek.RegistrerBok(2, "Git Push and break everything", "Christopher Mergeconflict", 2025, 10);
        bibliotek.RegistrerBok(3, "Koden virket igår", "Per Variabelsen", 2018, 10);
        bibliotek.RegistrerBok(4, "Det fungerte igår - en biografi", "Lars Nullpeker", 2022, 10);
        bibliotek.RegistrerBok(5, "48 laws of vibe coding", "Robert Reed", 2026, 10);
        bibliotek.RegistrerBok(6, "Stack overflow reddet karrieren min", "Ole Debugsen", 2022, 10);
        bibliotek.RegistrerBok(7, "LinkedIN Lunatics - how to avoid them (or beceome one)", "Chad Synergy", 2024, 10);
        bibliotek.RegistrerBok(8, "Today I Cried in the bathroom. Here's what it taught me about C#", "Bate Bat", 2025, 10);
        bibliotek.RegistrerBok(9, "Here is how to write 1000 words without saying anything", "Anthony Corporate", 2023, 10);

        //--While loop = kjører til brukeren avslutter menyen ------------- 
        bool kjør = true;
        while (kjør)
        {
            Console.WriteLine("\n=== UNIVERSITETSYSTEM ===");
            Console.WriteLine("[1] Logg inn");
            Console.WriteLine("[2] Registrer ny bruker");
            Console.WriteLine("[0] Avslutt");
            Console.Write("Velg: ");
            string valg = Console.ReadLine();

            switch (valg)
            {
                case "1":
                    Bruker bruker = MenyLoggInn(register);
                    if (bruker != null)
                        VisRiktigMeny(bruker, kursRegisteret, bibliotek, register);
                    break;

                case "2":
                    MenyRegistrerNyBruker(register);
                    break;

                case "0":
                    kjør = false;
                    Console.WriteLine("Avslutter systemet. Ha en fin dag!");
                    break;

                default:
                    Console.WriteLine("Ugyldig valg, prøv igjen.");
                    break;
            }
        }
    }


//--Innlogging og registrering -------------------------------

    static Bruker MenyLoggInn(Brukerregister register)
    {
        Console.Write("Brukernavn: ");
        string brukernavn = Console.ReadLine();

        Console.Write("Passord: ");
        string passord = Console.ReadLine();

        return register.LoggInn(brukernavn, passord);
    }

    static void MenyRegistrerNyBruker(Brukerregister register)
    {
        Console.WriteLine("\n[1] Registrer som student");
        Console.WriteLine("[2] Registrer som faglærer");
        Console.WriteLine("[3] Registrer som bibliotekar");
        Console.Write("Velg rolle: ");
        string rolleValg = Console.ReadLine();

        Console.Write("Navn: ");
        string navn = Console.ReadLine();

        Console.Write("E-post: ");
        string epost = Console.ReadLine();

        Console.Write("Brukernavn: ");
        string brukernavn = Console.ReadLine();

        Console.Write("Passord: ");
        string passord = Console.ReadLine();

        if (rolleValg == "1")
        {
            int studentID = LesInt("StudentID: ");
            bool ok = register.RegistrerStudent(studentID, navn, epost, brukernavn, passord);
            Console.WriteLine(ok ? "Student registrert!" : "Kunne ikke registrere student.");
        }
        else if (rolleValg == "2")
        {
            int ansattID = LesInt("AnsattID: ");
            bool ok = register.RegistrerAnsatt(ansattID, navn, epost, brukernavn, passord, Rolletype.Faglærer, "IT");
            Console.WriteLine(ok ? "Faglærer registrert!" : "Kunne ikke registrere faglærer.");
        }
        else if (rolleValg == "3")
        {
            int ansattID = LesInt("AnsattID: ");
            bool ok = register.RegistrerAnsatt(ansattID, navn, epost, brukernavn, passord, Rolletype.Bibliotekar, "Bibliotek");
            Console.WriteLine(ok ? "Bibliotekar registrert!" : "Kunne ikke registrere bibliotekar.");
        }
        else
        {
            Console.WriteLine("Ugyldig valg.");
        }
    }

//-- Rolle meny ---------------------------------------------------------------------------------------------

    static void VisRiktigMeny(Bruker bruker, KursRegisteret kursRegisteret,
                               Bibliotek bibliotek, Brukerregister register)
    {
        if (bruker is Student student)
        {
            StudentMeny(student, kursRegisteret, bibliotek);
        }
        else if (bruker is Ansatt ansatt)
        {
            if (ansatt.ErFaglærer())
                FaglærerMeny(ansatt, kursRegisteret, bibliotek, register);
            else if (ansatt.ErBibliotekar())
                BibliotekarMeny(ansatt, bibliotek);
            else
                Console.WriteLine("Denne rollen har ingen meny ennå.");
        }
    }

//--Student meny ------------------------------------------------------------------------------------

    static void StudentMeny(Student student, KursRegisteret kursRegisteret, Bibliotek bibliotek)
    {
        bool loggetInn = true;
        while (loggetInn)
        {
            Console.WriteLine($"\n--- STUDENTMENY ({student.Navn}) ---");
            Console.WriteLine("[1] Meld meg på kurs");
            Console.WriteLine("[2] Meld meg av kurs");
            Console.WriteLine("[3] Se mine kurs");
            Console.WriteLine("[4] Se mine karakterer");
            Console.WriteLine("[5] Søk på bok");
            Console.WriteLine("[6] Lån bok");
            Console.WriteLine("[7] Returner bok");
            Console.WriteLine("[0] Logg ut");
            Console.Write("Velg: ");
            string valg = Console.ReadLine();

            switch (valg)
            {
                case "1":
                    MeldPåKurs(student, kursRegisteret);
                    break;
                case "2":
                    MeldAvKurs(student, kursRegisteret);
                    break;
                case "3":
                    VisMineKurs(student, kursRegisteret);
                    break;
                case "4":
                    student.VisKarakterer();
                    break;
                case "5":
                    MenySøkPåBok(bibliotek);
                    break;
                case "6":
                    MenyLånBok(bibliotek, student);
                    break;
                case "7":
                    MenyReturnertBok(bibliotek);
                    break;
                case "0":
                    loggetInn = false;
                    Console.WriteLine("Du er nå logget ut.");
                    break;
                default:
                    Console.WriteLine("Ugyldig valg.");
                    break;
            }
        }
    }

//--Faglærer meny -----------------------------------------------------------

    static void FaglærerMeny(Ansatt ansatt, KursRegisteret kursRegisteret,
                              Bibliotek bibliotek, Brukerregister register)
    {
        bool loggetInn = true;
        while (loggetInn)
        {
            Console.WriteLine($"\n--- FAGLÆRERMENY ({ansatt.Navn}) ---");
            Console.WriteLine("[1] Opprett kurs");
            Console.WriteLine("[2] Søk på kurs");
            Console.WriteLine("[3] Registrer pensum til kurs");
            Console.WriteLine("[4] Sett karakter til student");
            Console.WriteLine("[5] Søk på bok");
            Console.WriteLine("[6] Lån bok");
            Console.WriteLine("[7] Returner bok");
            Console.WriteLine("[0] Logg ut");
            Console.Write("Velg: ");
            string valg = Console.ReadLine();

            switch (valg)
            {
                case "1":
                    MenyOpprettKurs(kursRegisteret);
                    break;
                case "2":
                    MenySøkPåKurs(kursRegisteret);
                    break;
                case "3":
                    MenyRegistrerPensum(kursRegisteret);
                    break;
                case "4":
                    MenySettKarakter(kursRegisteret, register);
                    break;
                case "5":
                    MenySøkPåBok(bibliotek);
                    break;
                case "6":
                    MenyLånBok(bibliotek, ansatt);
                    break;
                case "7":
                    MenyReturnertBok(bibliotek);
                    break;
                case "0":
                    loggetInn = false;
                    Console.WriteLine("Du er nå logget ut.");
                    break;
                default:
                    Console.WriteLine("Ugyldig valg.");
                    break;
            }
        }
    }

 //---Bibliotek menyy ------------------------------------------------------

    static void BibliotekarMeny(Ansatt ansatt, Bibliotek bibliotek)
    {
        bool loggetInn = true;
        while (loggetInn)
        {
            Console.WriteLine($"\n--- BIBLIOTEKMENY ({ansatt.Navn}) ---");
            Console.WriteLine("[1] Registrer bok");
            Console.WriteLine("[2] Se aktive lån");
            Console.WriteLine("[3] Se lånehistorikk");
            Console.WriteLine("[4] Vis alle bøker");
            Console.WriteLine("[0] Logg ut");
            Console.Write("Velg: ");
            string valg = Console.ReadLine();

            switch (valg)
            {
                case "1":
                    MenyRegistrerBok(bibliotek);
                    break;
                case "2":
                    bibliotek.AktiveLån();
                    break;
                case "3":
                    bibliotek.SkrivHistorikk();
                    break;
                case "4":
                    bibliotek.SkrivUtAlleBøker();
                    break;
                case "0":
                    loggetInn = false;
                    Console.WriteLine("Du er nå logget ut.");
                    break;
                default:
                    Console.WriteLine("Ugyldig valg.");
                    break;
            }
        }
    }

    
    // -- Menymetoder ----------
    static void MenyOpprettKurs(KursRegisteret kursRegisteret)
    {
        Console.Write("Kurskode: ");
        string kode = Console.ReadLine();

        Console.Write("Navn: ");
        string navn = Console.ReadLine();

        int sp = LesInt("Studiepoeng: ");
        int maks = LesInt("Maks plasser: ");

        bool ok = kursRegisteret.OpprettKurs(kode, navn, sp, maks);
        Console.WriteLine(ok ? "Kurs opprettet." : "Kunne ikke opprette kurs (duplikat eller tomt felt).");
    }

    static void MenySøkPåKurs(KursRegisteret kursRegisteret)
    {
        Console.Write("Søk (kode eller navn): ");
        string søk = Console.ReadLine();

        List<Kurs> treff = kursRegisteret.SøkKurs(søk);

        if (treff.Count == 0)
        {
            Console.WriteLine("Ingen treff.");
            return;
        }

        foreach (var k in treff)
            Console.WriteLine(" - " + k.ToString());
    }

    static void MenyRegistrerPensum(KursRegisteret kursRegisteret)
    {
        Console.Write("Kurskode: ");
        string kode = Console.ReadLine();

        Kurs kurs = kursRegisteret.FinnKurs(kode);
        if (kurs == null)
        {
            Console.WriteLine("Fant ikke kurset.");
            return;
        }

        Console.Write("Pensum: ");
        string pensum = Console.ReadLine();

        kurs.RegistrerPensum(pensum);
        Console.WriteLine("Pensum registrert.");
    }

    static void MenySettKarakter(KursRegisteret kursRegisteret, Brukerregister register)
    {
        Console.Write("Kurskode: ");
        string kode = Console.ReadLine();

        Kurs kurs = kursRegisteret.FinnKurs(kode);
        if (kurs == null)
        {
            Console.WriteLine("Fant ikke kurset.");
            return;
        }

        Console.Write("Studentens brukernavn: ");
        string brukernavn = Console.ReadLine();

        Bruker funnet = register.FinnBruker(brukernavn);
        if (funnet == null || !(funnet is Student))
        {
            Console.WriteLine("Fant ikke studenten.");
            return;
        }

        Student student = (Student)funnet;

        Console.Write("Karakter (A-F): ");
        string karakter = Console.ReadLine();

        bool ok = kurs.SettKarakter(student, karakter);
        Console.WriteLine(ok ? "Karakter satt." : "Studenten er ikke påmeldt dette kurset.");
    }

    static void MeldPåKurs(Student student, KursRegisteret kursRegisteret)
    {
        Console.Write("Kurskode: ");
        string kode = Console.ReadLine();

        Kurs kurs = kursRegisteret.FinnKurs(kode);
        if (kurs == null)
        {
            Console.WriteLine("Fant ikke kurset.");
            return;
        }

        bool ok = kurs.MeldPaStudent(student);
        Console.WriteLine(ok ? "Du er nå påmeldt kurset." : "Kunne ikke melde på (fullt eller allerede påmeldt).");
    }

    static void MeldAvKurs(Student student, KursRegisteret kursRegisteret)
    {
        Console.Write("Kurskode: ");
        string kode = Console.ReadLine();

        Kurs kurs = kursRegisteret.FinnKurs(kode);
        if (kurs == null)
        {
            Console.WriteLine("Fant ikke kurset.");
            return;
        }

        bool ok = kurs.MeldAvStudent(student);
        Console.WriteLine(ok ? "Du er nå avmeldt kurset." : "Du var ikke påmeldt dette kurset.");
    }

    static void VisMineKurs(Student student, KursRegisteret kursRegisteret)
    {
        if (student.Emnekoder.Count == 0)
        {
            Console.WriteLine("Du er ikke påmeldt noen kurs.");
            return;
        }

        Console.WriteLine("\n--- Dine kurs ---");
        foreach (string kode in student.Emnekoder)
        {
            Kurs kurs = kursRegisteret.FinnKurs(kode);
            if (kurs != null)
                Console.WriteLine(" - " + kurs.ToString());
            else
                Console.WriteLine($" - {kode} (kursinfo ikke tilgjengelig)");
        }
    }

    static void MenySøkPåBok(Bibliotek bibliotek)
    {
        Console.Write("Søk (tittel, forfatter eller ID): ");
        string input = Console.ReadLine();

        int id;
        if (int.TryParse(input, out id))
        {
            Bok bok = bibliotek.FinnBok(id);
            Console.WriteLine(bok == null ? "Fant ingen bok med den ID-en." : bok.ToString());
            return;
        }

        List<Bok> treff = bibliotek.SøkBok(input);
        if (treff.Count == 0)
        {
            Console.WriteLine("Ingen treff.");
            return;
        }

        foreach (var b in treff)
            Console.WriteLine(b.ToString());
    }

    static void MenyLånBok(Bibliotek bibliotek, Bruker låner)
    {
        int bokId = LesInt("Bok-ID: ");
        bool ok = bibliotek.LånBok(bokId, låner);
        Console.WriteLine(ok ? "Bok utlånt." : "Kunne ikke låne ut (finnes ikke eller ikke tilgjengelig).");
    }

    static void MenyReturnertBok(Bibliotek bibliotek)
    {
        int bokId = LesInt("Bok-ID som returneres: ");
        bool ok = bibliotek.ReturnerBok(bokId);
        Console.WriteLine(ok ? "Bok returnert." : "Ingen aktivt lån funnet på denne boken.");
    }

    static void MenyRegistrerBok(Bibliotek bibliotek)
    {
        int id = LesInt("ID: ");
        Console.Write("Tittel: ");
        string tittel = Console.ReadLine();

        Console.Write("Forfatter: ");
        string forfatter = Console.ReadLine();

        int år = LesInt("År: ");
        int antall = LesInt("Antall eksemplarer: ");

        bool ok = bibliotek.RegistrerBok(id, tittel, forfatter, år, antall);
        Console.WriteLine(ok ? "Bok registrert." : "Kunne ikke registrere bok.");
    }
    
    // -- Hjelpemetoder-----
    static int LesInt(string tekst)
    {
        while (true)
        {
            Console.Write(tekst);
            string input = Console.ReadLine();

            int tall;
            if (int.TryParse(input, out tall))
                return tall;

            Console.WriteLine("Ugyldig input — skriv et helt tall.");
        }
    }
}