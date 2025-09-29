using System.ComponentModel.Design;

public class UlamkiApp
{

    public static void Main(String[] args)
    {
        wyswietlUlamek(48, 18);

        wyswietlUlamek(100, 25);

        wyswietlUlamek(17, 13);

    }

    public static void wyswietlUlamek(int licznik, int mianownik)
    {
        Console.WriteLine("Ułamek: "+licznik+" / "+mianownik);
        int nwd = Nwd(licznik, mianownik);
        Console.WriteLine("Ulamek skrucony:" + (licznik / nwd) + "/" + (mianownik / nwd));
        Console.WriteLine("--");
    }
    /********************************************************************
     * nazwa funkcji - wyswietlUlamek
     * Opis funkcji - oblicza skórcenie ułamka oraz tworzy ulamek 
     * parametry -    licznik - pobiera licznik do jednego ułamka
     *                mianownik - pobiera mianownik jednego ułamka
     * zwracany typ i opis - brak
     * wykonał - Kamil szat
    ********************************************************************/

    public static int Nwd(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    /********************************************************************
     * nazwa funkcji - NWD
     * Opis funkcji - oblicza skórcenie ułamka 
     * parametry -    licznik - pobiera licznik do jednego ułamka
     *                mianownik - pobiera mianownik jednego ułamka
     * zwracany typ i opis - int - 
     * wykonał - Kamil szat
    ********************************************************************/
}

}

