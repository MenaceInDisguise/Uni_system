using System;
using System.Collections.Generic;

namespace IS110_Obligatorisk_innlevering;

//*** Denne delen håndeterer registrering av studenter og innlogging av alle brukere i systemet.
//*** Inneholder en liste for studenter og en for ansatte.

public class Brukerregister
{
	public List<Student> Studenter { get; private set; }
	public List<Ansatt> Ansatte { get; private set; }

	public Brukerregister()
	{
		Studenter = new List<Student>();
		Ansatte = new List<Ansatt>();
	}
	
	//*** Registrerer ny student og returnerer false hvis brukernavnet allerede er tatt.
	public bool RegistrerStudent(int StudentID, string navn, string epost, string brukernavn, string passord)
	{
		if (FinnBruker(brukernavn) != null)
		{
			Console.WriteLine("Brukernavnet er allerede tatt.");
			return false;
		}

		Studenter.Add(new Student(StudentID, navn, epost, brukernavn, passord));
		return true;
	}
	
	//***Registrerer ny utvekslingsstudent, returnerer false om navnet er tatt
	public bool RegistrerUtvekslingsstudent(int StudentID, string navn, string epost, string brukernavn, string passord, string hjemuniversitet, string land, DateTime fraDato, DateTime tilDato)
	{
		if (FinnBruker(brukernavn) != null)
		{
			Console.WriteLine("brukernavnet er allerede tatt.");
			return false;
		}
		Studenter.Add(new Utvekslingsstudent(StudentID, navn, epost, brukernavn, passord, hjemuniversitet, land, fraDato, tilDato));
		return true;
	}

	//*** Registrerer ny ansatt, og returnerer false hvis brukernavnet er tatt. 
	public bool RegistrerAnsatt(int AnsattID, string navn, string epost, string brukernavn, string passord, Rolletype rolle, string avdeling)
	{
		if (FinnBruker(brukernavn) != null)
		{
			Console.WriteLine("Brukernavn allerede tatt.");
			return false;
		}

		Ansatte.Add(new Ansatt(AnsattID, navn, epost, brukernavn, passord, rolle, avdeling));
		return true;
	}
	
	//*** Ser gjennom en liste med studenter og ansatte etter brukernavn. Objektet blir returnet om navnet er funnet, null hvis ikke.
	public Bruker FinnBruker(string brukernavn)
	{
		foreach (var student in Studenter)
		{
			if (student.Brukernavn == brukernavn)
				return student;
		}

		foreach (var ansatt in Ansatte)
		{
			if (ansatt.Brukernavn == brukernavn)
				return ansatt;
		}

		return null;
	}
	//*** Prøver å logge inn bruker med brukernavn og passord. Returnerer objekt hvis det lykkes, null hvis ikke. 
	public Bruker LoggInn(string brukernavn, string passord)
	{
		Bruker funnet = FinnBruker(brukernavn);

		if (funnet == null)
		{
			Console.WriteLine("Brukernavn ikke funnet");
			return null;
		}

		if (!funnet.SjekkPassord(passord))
		{
			Console.WriteLine("Feil passord.");
			return null;
		}

		Console.WriteLine($"Velkommen, {funnet.Navn}.");
		return funnet;
	}
}
