using static System.Console;

OutputEncoding = System.Text.Encoding.UTF8;

string plec;
while (true)
{
    Naglowek();
    Write("Podaj płeć (m - mężczyzna, k - kobieta): ");
    plec = (ReadLine() ?? "").ToLower();
    if (plec == "m" || plec == "k") break;
    
    WriteLine("Nieprawidłowa odpowiedź");
    Thread.Sleep(2000);
}

string koncowka;
if (plec == "m") koncowka = "eś";
else koncowka = "aś";

double litry_piwa = PobierzLiczbe($"Ile litrów piwa (5%) wypił{koncowka}: ");
double ml_czystej = PobierzLiczbe($"Ile ml wódki czystej (40%) wypił{koncowka}: ");
double ml_kolorowej = PobierzLiczbe($"Ile ml wódki kolorowej (30%) wypił{koncowka}: ");
double ml_wina = PobierzLiczbe($"Ile ml wina (12%) wypił{koncowka}: ");
double waga = PobierzLiczbe("Podaj swoją wagę w kg: ");
double czas_od_picia = PobierzLiczbe($"Ile godzin temu skończył{koncowka} pić? ");

double ile_gramow = litry_piwa * 40 + ml_czystej * 0.32 + ml_kolorowej * 0.24 + ml_wina * 0.096;

double k_wspolczynnik;
if (plec == "m") k_wspolczynnik = 0.7;
else k_wspolczynnik = 0.6;

double wynik_po_spozyciu = ile_gramow / (waga * k_wspolczynnik);
double wynik_koncowy = wynik_po_spozyciu - 0.15 * czas_od_picia;

if (wynik_koncowy < 0) wynik_koncowy = 0;

Naglowek();
WriteLine($"Twój szacowany wynik to: {Math.Round(wynik_koncowy, 2)} promila.");

if (wynik_koncowy > 0.2) WriteLine("NIE PROWADŹ ŻADNYCH POJAZDÓW!");
else WriteLine("Wygląda na to, że możesz jechać.");

WriteLine("\nNaciśnij dowolny klawisz, aby zamknąć");
ReadKey();

void Naglowek()
{
    Clear();
    WriteLine("Alkomat");
    WriteLine("Oblicz liczbę promili w organiźmie\n");
}

double PobierzLiczbe(string pytanie)
{
    double liczba;
    while (true)
    {
        Naglowek();
        Write(pytanie);
        if (double.TryParse(ReadLine() ?? "", out liczba) && liczba >= 0) return liczba;
        
        WriteLine("Nieprawidłowa odpowiedź");
        Thread.Sleep(2000);
    }
}