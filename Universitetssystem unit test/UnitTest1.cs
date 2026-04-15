using NUnit.Framework;

namespace Uni_system.Tests;

// Enhetstester for systemet

[TestFixture]
public class EnhetsTest
{
    //Test 1 = Studenten skal ikke ha muligheten til å registrere seg på et kurs to ganger.
    [Test]
    public void Student_DobbelOppmelding()
    {
        //Oppsett =/ Arrange
        var student = new IS110_Obligatorisk_innlevering.Student(1, "Test Student", "test@uia.no", "teststudent", "passord");

        var kurs = new IS110_Obligatorisk_innlevering.Kurs("IS110", "Programmering", 10, 30);

        // Utførelse =/ Act
        kurs.MeldPaStudent(student);
        bool resultat = kurs.MeldPaStudent(student);

        // Resultat sjekker =/ Assert
        Assert.That(resultat, Is.False, "En student skal ikke ha muligheten til å registrere seg på et kurs to ganger.");
    }

    // Test 2 = FULLT KURS avviser nye studenter
    [Test]
    public void Kurs_Fullt()
    {
        var kurs = new IS110_Obligatorisk_innlevering.Kurs("IS111", "Databaser", 10, 1);

        var student1 = new IS110_Obligatorisk_innlevering.Student(1, "Test1", "test@uia.no", "tester1", "passord");

        var student2 = new IS110_Obligatorisk_innlevering.Student(2, "Test2", "Test2@uia.no", "tester2", "passord");

        kurs.MeldPaStudent(student1);
        bool resultat = kurs.MeldPaStudent(student2);

        Assert.That(resultat, Is.False, "Fullt kurs kan ikke ha flere studenter");
    }

    //Test 3 = bok uten tilgjengelige kopier kan ikke lånes ut
    [Test]

    public void Utilgjengelig_bøker()
    {
        var bibliotek = new IS110_Obligatorisk_innlevering.Bibliotek();
        bibliotek.RegistrerBok(1, "testbok", "Trump Suger", 2026, 1);

        var låner = new IS110_Obligatorisk_innlevering.Student(1, "testStudent", "testStudent@uia.no", "testu", "123test");

        bibliotek.LånBok(1, låner);
        bool resultat = bibliotek.LånBok(1, låner);

        Assert.That(resultat, Is.False, "Ingen tilgjengelige bøker");
    }

    //Test 4 = Når en bok blir returnert, øker det antall eksemplarer på lager

    [Test]

    public void Returnert_bøker()
    {
        var bibliotek = new IS110_Obligatorisk_innlevering.Bibliotek();
        bibliotek.RegistrerBok(1, "testbok2", "Trump criminal", 2026, 1);

        var låner = new IS110_Obligatorisk_innlevering.Student(1, "testStudent2", "testStudent2@uia.no", "testu2", "123test2");

        bibliotek.LånBok(1, låner);

        bibliotek.ReturnerBok(1);

        var bok = bibliotek.FinnBok(1);

        Assert.That(bok.Tilgjengelig(), Is.EqualTo(1), "Boken er tilgjengelig etter innlevering.");
    }


}