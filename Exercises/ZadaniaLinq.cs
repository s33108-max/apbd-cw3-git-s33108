using LinqConsoleLab.PL.Data;
using LinqConsoleLab.PL.Models;
using LinqConsoleLab.PL;
using static LinqConsoleLab.PL.Data.DaneUczelni;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    /// <summary>
    /// Zadanie:
    /// Wyszukaj wszystkich studentów mieszkających w Warsaw.
    /// Zwróć numer indeksu, pełne imię i nazwisko oraz miasto.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko, Miasto
    /// FROM Studenci
    /// WHERE Miasto = 'Warsaw';
    /// </summary>
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
       return Studenci
            .Where(s => s.Miasto == "Warsaw")
            .Select(s => $"{s.NumerIndeksu}, {s.Imie} {s.Nazwisko}, {s.Miasto}");
       
       // return from s in Studenci
       //     where s.Miasto == "Warsaw"
       //     select $"{s.NumerIndeksu}, {s.Imie} {s.Nazwisko}, {s.Miasto}";
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj listę adresów e-mail wszystkich studentów.
    /// Użyj projekcji, tak aby w wyniku nie zwracać całych obiektów.
    ///
    /// SQL:
    /// SELECT Email
    /// FROM Studenci;
    /// </summary>
    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return Studenci.Select(s => s.Email);
        // return from s in Studenci
        //     select s.Email;

    }

    /// <summary>
    /// Zadanie:
    /// Posortuj studentów alfabetycznie po nazwisku, a następnie po imieniu.
    /// Zwróć numer indeksu i pełne imię i nazwisko.
    ///
    /// SQL:
    /// SELECT NumerIndeksu, Imie, Nazwisko
    /// FROM Studenci
    /// ORDER BY Nazwisko, Imie;
    /// </summary>
    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return Studenci
            .OrderBy(s => s.Nazwisko)
            .ThenBy(s => s.Imie)
            .Select (s => $"{s.NumerIndeksu}, {s.Imie} {s.Nazwisko}");
        
        // return from s in Studenci
        //     orderby s.Nazwisko, s.Imie // Po przecinku dodajemy kolejne kryteria (jak w SQL)
        //     select $"{s.NumerIndeksu}, {s.Imie} {s.Nazwisko}";
    
    }

    /// <summary>
    /// Zadanie:
    /// Znajdź pierwszy przedmiot z kategorii Analytics.
    /// Jeżeli taki przedmiot nie istnieje, zwróć komunikat tekstowy.
    ///
    /// SQL:
    /// SELECT TOP 1 Nazwa, DataStartu
    /// FROM Przedmioty
    /// WHERE Kategoria = 'Analytics';
    /// </summary>
    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiotAnalitycs = Przedmioty.FirstOrDefault(p => p.Kategoria == "Analytics");
        if (przedmiotAnalitycs != null) 
        {
            return new[] { $"{przedmiotAnalitycs.Nazwa}, {przedmiotAnalitycs.DataStartu}" };
        }
        return new[] { "Brak przedmiotu" };
        
        // var przedmiot = (from p in Przedmioty
        //     where p.Kategoria == "Analytics"
        //     select p).FirstOrDefault();
        //
        // return przedmiot != null 
        //     ? new[] { $"{przedmiot.Nazwa}, {przedmiot.DataStartu}" } 
        //     : new[] { "Brak przedmiotu" };
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy w danych istnieje przynajmniej jeden nieaktywny zapis.
    /// Zwróć jedno zdanie z odpowiedzią True/False albo Tak/Nie.
    ///
    /// SQL:
    /// SELECT CASE WHEN EXISTS (
    ///     SELECT 1
    ///     FROM Zapisy
    ///     WHERE CzyAktywny = 0
    /// ) THEN 1 ELSE 0 END;
    /// </summary>
    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        bool CzyIstnieje = Zapisy.Any(z => z.CzyAktywny == false);
        return new[] { CzyIstnieje ? "Tak": "Nie" };
        // bool czyIstnieje = (from z in Zapisy
        //     where z.CzyAktywny == false
        //     select z).Any();
        //
        // return new[] { czyIstnieje ? "Tak" : "Nie" };
    }

    /// <summary>
    /// Zadanie:
    /// Sprawdź, czy każdy prowadzący ma uzupełnioną nazwę katedry.
    /// Warto użyć metody, która weryfikuje warunek dla całej kolekcji.
    ///
    /// SQL:
    /// SELECT CASE WHEN COUNT(*) = COUNT(Katedra)
    /// THEN 1 ELSE 0 END
    /// FROM Prowadzacy;
    /// </summary>
    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        bool czyWszyscy = DaneUczelni.Prowadzacy.All(p => !string.IsNullOrEmpty(p.Katedra));

        return new[] { czyWszyscy ? "Tak" : "Nie" };
        
        // bool czyWszyscy = (from p in Prowadzacy 
        //     select p).All(p => !string.IsNullOrEmpty(p.Katedra));
        //
        // return new[] { czyWszyscy ? "Tak" : "Nie" };
    }

    /// <summary>
    /// Zadanie:
    /// Policz, ile aktywnych zapisów znajduje się w systemie.
    ///
    /// SQL:
    /// SELECT COUNT(*)
    /// FROM Zapisy
    /// WHERE CzyAktywny = 1;
    /// </summary>
    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        int ilosc = Zapisy.Count(z => z.CzyAktywny == true);
        return new[] { ilosc.ToString() };
        
        
        // var ilosc = (from z in Zapisy
        //     where z.CzyAktywny == true
        //     select z).Count();

        // return new[] { ilosc.ToString() };
    }

    /// <summary>
    /// Zadanie:
    /// Pobierz listę unikalnych miast studentów i posortuj ją rosnąco.
    ///
    /// SQL:
    /// SELECT DISTINCT Miasto
    /// FROM Studenci
    /// ORDER BY Miasto;
    /// </summary>
    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return Studenci
            .Select(z => z.Miasto)
            .Distinct()
            .OrderBy(z => z);
        //return (from s in Studenci
        //  select s.Miasto).Distinct().OrderBy(miasto => miasto);
    }

    /// <summary>
    /// Zadanie:
    /// Zwróć trzy najnowsze zapisy na przedmioty.
    /// W wyniku pokaż datę zapisu, identyfikator studenta i identyfikator przedmiotu.
    ///
    /// SQL:
    /// SELECT TOP 3 DataZapisu, StudentId, PrzedmiotId
    /// FROM Zapisy
    /// ORDER BY DataZapisu DESC;
    /// </summary>
    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return Zapisy
            .OrderByDescending(z => z.DataZapisu) 
            .Take(3)                              
            .Select(z => $"{z.DataZapisu}, {z.StudentId}, {z.PrzedmiotId}");
        
        // return (from z in Zapisy
        //     orderby z.DataZapisu descending // descending to słówko z Query Syntax, zastępuje OrderByDescending
        //     select $"{z.DataZapisu}, {z.StudentId}, {z.PrzedmiotId}").Take(3);
    }

    /// <summary>
    /// Zadanie:
    /// Zaimplementuj prostą paginację dla listy przedmiotów.
    /// Załóż stronę o rozmiarze 2 i zwróć drugą stronę danych.
    ///
    /// SQL:
    /// SELECT Nazwa, Kategoria
    /// FROM Przedmioty
    /// ORDER BY Nazwa
    /// OFFSET 2 ROWS FETCH NEXT 2 ROWS ONLY;
    /// </summary>
    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        return Przedmioty
            .OrderBy(p => p.Nazwa) 
            .Skip(2)               
            .Take(2)               
            .Select(p => $"{p.Nazwa}, {p.Kategoria}");
        
        // return (from p in Przedmioty
        //     orderby p.Nazwa
        //     select $"{p.Nazwa}, {p.Kategoria}").Skip(2).Take(2);
    }

    /// <summary>
    /// Zadanie:
    /// Połącz studentów z zapisami po StudentId.
    /// Zwróć pełne imię i nazwisko studenta oraz datę zapisu.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, z.DataZapisu
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId;
    /// </summary>
    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        // return from s in Studenci
        //     join z in Zapisy on s.Id equals z.StudentId
        //     select $"{s.Imie} {s.Nazwisko}, {z.DataZapisu}";
        
        return Studenci
            .Join(
                Zapisy,                   
                s => s.Id,                
                z => z.StudentId,         
                (s, z) => $"{s.Imie} {s.Nazwisko}, {z.DataZapisu}" 
            );
    
    }

    /// <summary>
    /// Zadanie:
    /// Przygotuj wszystkie pary student-przedmiot na podstawie zapisów.
    /// Użyj podejścia, które pozwoli spłaszczyć dane do jednej sekwencji wyników.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, p.Nazwa
    /// FROM Zapisy z
    /// JOIN Studenci s ON s.Id = z.StudentId
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId;
    /// </summary>
    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        // return from z in Zapisy
        //     join s in Studenci on z.StudentId equals s.Id
        //     join p in Przedmioty on z.PrzedmiotId equals p.Id
        //     select $"{s.Imie} {s.Nazwisko}, {p.Nazwa}";
        
        return Zapisy
            .Join(Studenci, z => z.StudentId, s => s.Id, (z, s) => new { z, s }) 
            .Join(Przedmioty, zs => zs.z.PrzedmiotId, p => p.Id, (zs, p) => $"{zs.s.Imie} {zs.s.Nazwisko}, {p.Nazwa}"); 
    }

    /// <summary>
    /// Zadanie:
    /// Pogrupuj zapisy według przedmiotu i zwróć nazwę przedmiotu oraz liczbę zapisów.
    ///
    /// SQL:
    /// SELECT p.Nazwa, COUNT(*)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        // return from z in Zapisy
        //     join p in Przedmioty on z.PrzedmiotId equals p.Id
        //     group z by p.Nazwa into g 
        //     select $"{g.Key}, {g.Count()}";
        
        return Zapisy
            .Join(Przedmioty, z => z.PrzedmiotId, p => p.Id, (z, p) => new { z, p })
            .GroupBy(zp => zp.p.Nazwa) 
            .Select(g => $"{g.Key}, {g.Count()}");
    }

    /// <summary>
    /// Zadanie:
    /// Oblicz średnią ocenę końcową dla każdego przedmiotu.
    /// Pomiń rekordy, w których ocena końcowa ma wartość null.
    ///
    /// SQL:
    /// SELECT p.Nazwa, AVG(z.OcenaKoncowa)
    /// FROM Zapisy z
    /// JOIN Przedmioty p ON p.Id = z.PrzedmiotId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY p.Nazwa;
    /// </summary>
    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        // return from z in Zapisy
        //     where z.OcenaKoncowa != null // Zostawiamy tylko wpisane oceny
        //     join p in Przedmioty on z.PrzedmiotId equals p.Id
        //     group z by p.Nazwa into g
        //     select $"{g.Key}, {g.Average(z => z.OcenaKoncowa)}";
        
        return Zapisy
            .Where(z => z.OcenaKoncowa != null) 
            .Join(Przedmioty, z => z.PrzedmiotId, p => p.Id, (z, p) => new { z, p })
            .GroupBy(zp => zp.p.Nazwa)
            .Select(g => $"{g.Key}, {g.Average(zp => zp.z.OcenaKoncowa)}");
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego prowadzącego policz liczbę przypisanych przedmiotów.
    /// W wyniku zwróć pełne imię i nazwisko oraz liczbę przedmiotów.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, COUNT(p.Id)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        // return from pr in Prowadzacy
        //     join p in Przedmioty on pr.Id equals p.ProwadzacyId into przedmiotyProwadzacego
        //     select $"{pr.Imie} {pr.Nazwisko}, {przedmiotyProwadzacego.Count()}";
        
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                Przedmioty, 
                pr => pr.Id, 
                p => p.ProwadzacyId, 
                (pr, przedmiotyProwadzacego) => $"{pr.Imie} {pr.Nazwisko}, {przedmiotyProwadzacego.Count()}"
            );
    }

    /// <summary>
    /// Zadanie:
    /// Dla każdego studenta znajdź jego najwyższą ocenę końcową.
    /// Pomiń studentów, którzy nie mają jeszcze żadnej oceny.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, MAX(z.OcenaKoncowa)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY s.Imie, s.Nazwisko;
    /// </summary>
    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        // return from z in Zapisy
        //     where z.OcenaKoncowa != null
        //     join s in Studenci on z.StudentId equals s.Id
        //     group z by new { s.Imie, s.Nazwisko } into g
        //     select $"{g.Key.Imie} {g.Key.Nazwisko}, {g.Max(z => z.OcenaKoncowa)}";
        return Zapisy
            .Where(z => z.OcenaKoncowa != null)
            .Join(Studenci, z => z.StudentId, s => s.Id, (z, s) => new { z, s })
            .GroupBy(zs => new { zs.s.Imie, zs.s.Nazwisko }) 
            .Select(g => $"{g.Key.Imie} {g.Key.Nazwisko}, {g.Max(zs => zs.z.OcenaKoncowa)}"); 
    }

    /// <summary>
    /// Wyzwanie:
    /// Znajdź studentów, którzy mają więcej niż jeden aktywny zapis.
    /// Zwróć pełne imię i nazwisko oraz liczbę aktywnych przedmiotów.
    ///
    /// SQL:
    /// SELECT s.Imie, s.Nazwisko, COUNT(*)
    /// FROM Studenci s
    /// JOIN Zapisy z ON s.Id = z.StudentId
    /// WHERE z.CzyAktywny = 1
    /// GROUP BY s.Imie, s.Nazwisko
    /// HAVING COUNT(*) > 1;
    /// </summary>
    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return Studenci
            .Join(Zapisy, s => s.Id, z => z.StudentId, (s, z) => new { s.Imie, s.Nazwisko, z.CzyAktywny })
            .Where(sz => sz.CzyAktywny == true)
            .GroupBy(sz => new { sz.Imie, sz.Nazwisko }) 
            .Where(g => g.Count() > 1)                   
            .Select(g => $"{g.Key.Imie} {g.Key.Nazwisko}, {g.Count()}");
        
        // return from s in Studenci
        //     join z in Zapisy on s.Id equals z.StudentId
        //     where z.CzyAktywny == true
        //     group z by new { s.Imie, s.Nazwisko } into g
        //     where g.Count() > 1
        //     select $"{g.Key.Imie} {g.Key.Nazwisko}, {g.Count()}";
    }

    /// <summary>
    /// Wyzwanie:
    /// Wypisz przedmioty startujące w kwietniu 2026, dla których żaden zapis nie ma jeszcze oceny końcowej.
    ///
    /// SQL:
    /// SELECT p.Nazwa
    /// FROM Przedmioty p
    /// JOIN Zapisy z ON p.Id = z.PrzedmiotId
    /// WHERE MONTH(p.DataStartu) = 4 AND YEAR(p.DataStartu) = 2026
    /// GROUP BY p.Nazwa
    /// HAVING SUM(CASE WHEN z.OcenaKoncowa IS NOT NULL THEN 1 ELSE 0 END) = 0;
    /// </summary>
    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return Przedmioty
            .Where(p => p.DataStartu.Month == 4 && p.DataStartu.Year == 2026) 
            .Join(Zapisy, p => p.Id, z => z.PrzedmiotId, (p, z) => new { p.Nazwa, z.OcenaKoncowa })
            .GroupBy(pz => pz.Nazwa)
            .Where(g => g.All(pz => pz.OcenaKoncowa == null)) 
            .Select(g => g.Key);

        
        // return from p in Przedmioty
        //        where p.DataStartu.Month == 4 && p.DataStartu.Year == 2026
        //        join z in Zapisy on p.Id equals z.PrzedmiotId
        //        group z by p.Nazwa into g
        //        where g.All(z => z.OcenaKoncowa == null)
        //        select g.Key;
        
    }

    /// <summary>
    /// Wyzwanie:
    /// Oblicz średnią ocen końcowych dla każdego prowadzącego na podstawie wszystkich jego przedmiotów.
    /// Pomiń brakujące oceny, ale pozostaw samych prowadzących w wyniku.
    ///
    /// SQL:
    /// SELECT pr.Imie, pr.Nazwisko, AVG(z.OcenaKoncowa)
    /// FROM Prowadzacy pr
    /// LEFT JOIN Przedmioty p ON p.ProwadzacyId = pr.Id
    /// LEFT JOIN Zapisy z ON z.PrzedmiotId = p.Id
    /// WHERE z.OcenaKoncowa IS NOT NULL
    /// GROUP BY pr.Imie, pr.Nazwisko;
    /// </summary>
    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy.Select(pr => 
        {
           
            var oceny = Przedmioty
                .Where(p => p.ProwadzacyId == pr.Id)
                .Join(Zapisy, p => p.Id, z => z.PrzedmiotId, (p, z) => z.OcenaKoncowa)
                .Where(ocena => ocena != null); 

            
            var srednia = oceny.Any() ? oceny.Average().ToString() : "Brak";
            return $"{pr.Imie} {pr.Nazwisko}, {srednia}";
        });


// return from pr in Prowadzacy
//        let oceny = (from p in Przedmioty
//                     where p.ProwadzacyId == pr.Id
//                     join z in Zapisy on p.Id equals z.PrzedmiotId
//                     where z.OcenaKoncowa != null
//                     select z.OcenaKoncowa)
//        select $"{pr.Imie} {pr.Nazwisko}, {(oceny.Any() ? oceny.Average().ToString() : "Brak")}";
}

/// <summary>
/// Wyzwanie:
/// Pokaż miasta studentów oraz liczbę aktywnych zapisów wykonanych przez studentów z danego miasta.
/// Posortuj wynik malejąco po liczbie aktywnych zapisów.
///
/// SQL:
/// SELECT s.Miasto, COUNT(*)
/// FROM Studenci s
/// JOIN Zapisy z ON s.Id = z.StudentId
/// WHERE z.CzyAktywny = 1
/// GROUP BY s.Miasto
/// ORDER BY COUNT(*) DESC;
/// </summary>
public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
{
    return Studenci
        .Join(Zapisy, s => s.Id, z => z.StudentId, (s, z) => new { s.Miasto, z.CzyAktywny })
        .Where(sz => sz.CzyAktywny == true)
        .GroupBy(sz => sz.Miasto)
        .OrderByDescending(g => g.Count()) 
        .Select(g => $"{g.Key}, {g.Count()}");


// return from s in Studenci
//        join z in Zapisy on s.Id equals z.StudentId
//        where z.CzyAktywny == true
//        group z by s.Miasto into g
//        orderby g.Count() descending
//        select $"{g.Key}, {g.Count()}";
}

private static NotImplementedException Niezaimplementowano(string nazwaMetody)
{
return new NotImplementedException(
    $"Uzupełnij metodę {nazwaMetody} w pliku Exercises/ZadaniaLinq.cs i uruchom polecenie ponownie.");
}
}
