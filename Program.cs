//Console.Write("Hello");
//Console.WriteLine("World");
using System.Data;
using System.Reflection.Metadata;

//Console.WriteLine("Jakub Socha");
//Console.WriteLine("Polsko-Japońska Szkoła Wyższa Technik Komputerowych");
//Console.Write("Chcę nauczyć się programować");
//int a = 6;
//float b = 6.5f;
//double c = 3.3d;
//string d = "jakub";
//char e = 'a';
//Console.WriteLine(d);
//Console.WriteLine($"|Imię:{d}");
//Console.Write("Podaj swoje imie: dddd");
//d = Console.ReadLine()!;
//Console.WriteLine($"|Imię:{d}");
//string f = "niebo";
//Console.Write("Co jest niebieskie");
//f = Console.ReadLine()!;
//Console.WriteLine($"|cos:{f}");
//Console.Write("Podaj wiek:");
//string wiekString = Console.ReadLine()!;
//int wiekInt = int.Parse(wiekString);
//Console.Write("Twój wiek za 5 lat: "+(wiekInt+5));
//Console.Write("Liczba złotych");
//string złotostring = Console.ReadLine()!;
//int złotoInt = int.Parse(złotostring);
//string Bo = Console.ReadLine()!;
//string kraina = Console.ReadLine()!;
//int wyprawa = int.Parse(Console.ReadLine()!);
//int 
// = int.Parse(Console.ReadLine()!);
//int exp = int.Parse(Console.ReadLine()!);

//float srexp = (float)exp/wyprawa;
//Console.WriteLine("srExp: "+srexp);
//Console.Write("Dziennik");
//Console.WriteLine("Bohater");
//string bohater = Console.ReadLine()!;
//Console.WriteLine("symbol");
//int poziom = int.Parse(Console.Read()!);
//Console.WriteLine("złoto") = Console.ReadLine()!;
//Console.WriteLine("Bohater");
//int punkty = 25;
//punkty = punkty + 10; 
//punkty = punkty * 2;
//int złoto = 15;
//Console.WriteLine("złoto");
//int liczba = int.Parse("dla");
//Console.WriteLine(liczba);
//string a = "Zeus";
//char symbol = 'A';
//int poziom = 15;
//int zloto = 20;
//int plecak = 25;
//bool mapa = true;
//Console.WriteLine($"bohater: {a}");
//Console.WriteLine($"Symbol na mapie: {symbol}");
//Console.WriteLine($"Poziom Doświadczenia: {poziom}");
//Console.WriteLine($"Waga Plecaka: {plecak}km");
//Console.WriteLine($"Liczba Złota {zloto}");
//Console.WriteLine($"Czy bohater ma mape? {mapa}");
//int punkty = 25;
//punkty = punkty + 25;
//punkty = punkty * 2;
//Console.WriteLine($"Liczba Doświadczenia {punkty}");
//int zloto = 15;
//zloto = zloto - 8;
//zloto = zloto + 15;
//Console.WriteLine($"Liczba Złota {zloto}");
//int NumerTreningu = 2;
//NumerTreningu++;
//Console.WriteLine($"Numer Treningu {NumerTreningu}");
//Console.WriteLine("Podaj racje żywnościową");
//int racja = int.Parse(Console.ReadLine()!);
//Console.WriteLine("Liczba Członków drużyny");
//int druzyna = int.Parse(Console.ReadLine()!);
//Console.WriteLine("Liczba Dni wyprawy");
//int dni = int.Parse(Console.WriteLine()!);

//int 1 = racja / druzyna;
//int 2 = racja % druzyna; 
//double 3 = dni / druzyna;
//double 4 = (dni / druzyna))


//Console.WriteLine("Podaj liczbe");
//int liczba = int.Parse(Console.ReadLine()!);

//if (liczba % 2 == 0)
//{

//Console.WriteLine("liczba jest parzysta");

//}
//else
//{
//Console.WriteLine("liczba jest nie parzysta");
//}

using System;
using System.Collections.Generic;

Console.Write("Jaki program chcesz odpalić?:");
int ZADANIE = int.Parse(Console.ReadLine()!);

//ZAD5.1:
if(ZADANIE == 1)
{
    int[] zlotoWTurach = {5, 12, 0, 8, 15};

    for (int i = 0; i < zlotoWTurach.Length; i++)
    {
        Console.WriteLine($"Tura {i + 1}: {zlotoWTurach[i]} sztuk złota");
    }

    int suma = 0;
    int liczbaDobrychTur = 0;

    foreach (int zloto in zlotoWTurach)
    {
        suma += zloto;
        if (zloto >= 10)
        {
            liczbaDobrychTur++; 
        }
    }

    double srednia = (double)suma / zlotoWTurach.Length;


    Console.WriteLine($"Suma: {suma}");
    Console.WriteLine($"Średnio na ture: {srednia:F2}");
    Console.WriteLine($"Tury z wynikiem co najmniej 10: {liczbaDobrychTur}");
    Console.WriteLine("OD KOŃCA:");
    for (int i = zlotoWTurach.Length - 1; i >= 0; i--)
    {
        Console.WriteLine($"Tura {i + 1}: {zlotoWTurach[i]}");
    }
}

//ZAD5.2:
if(ZADANIE == 2)
{
    //1:
    List<string> plecak = new List<string> { "Miecz", "Mikstura", "Pochodnia" };
    const int limit = 6;

    Console.WriteLine($"=== PLECAK ({plecak.Count}/{limit}) ===");
    for(int i = 0; i < plecak.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {plecak[i]}");
    }

    //2:
    Console.Write("Podaj nazwę przedmiotów do dodania:");
    string nowy = Console.ReadLine()!;
    plecak.Add(nowy);
    Console.WriteLine($"Dodano: {nowy}");

    //3:
    if (plecak.Contains("Mikstura"))
    {
        Console.WriteLine("Masz Miksture w plecaku.");
        //4
        bool usunieto = plecak.Remove("Mikstura");
        Console.WriteLine(usunieto ? "Mikstura została użyta i usunięta." : "Nie udało sie usunąc.");
    }
    else
    {
        Console.WriteLine("Nie masz Mikstury.");
    }

    //5:
    Console.WriteLine($" === Plecak ({plecak.Count}/{limit}) ===");
    for (int i = 0; i < plecak.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {plecak[i]}");
    }   
}

//ZAD5.3:

if (ZADANIE == 3)
{
    Dictionary<String, int> ceny = new Dictionary<string, int>
    {
        { "Mikstura", 15 },
        { "Pochodnia", 5 },
        { "Miecz", 40 },
    };

    Console.WriteLine($"Liczba pozycji w cenniku: {ceny.Count}");

    //1:
    Console.WriteLine("=== CENNIK ===");
    foreach (KeyValuePair<string, int> para in ceny)
    {
        Console.WriteLine($"{para.Key}: {para.Value} sztuk złota");
    }

    Console.WriteLine("Podaj nazwe przedmiotu:");
    string nazwa = Console.ReadLine()!;

    if (ceny.ContainsKey(nazwa))
    {
        Console.WriteLine($"Cena: {ceny[nazwa]} sztuk złota");
    }
    else
    {
        Console.WriteLine("Nie ma Takiego przedmiotu");
    }
    //3:

    ceny["Mikstura"] = 12;
    Console.WriteLine("Cena mikstury zmieniona na 12");
    //4:

    Console.WriteLine("=== Cennik ===");
    foreach (KeyValuePair<string, int> para in ceny)
    {
        Console.WriteLine($"{para.Key}: {para.Value} sztuk złota.");
    }

}