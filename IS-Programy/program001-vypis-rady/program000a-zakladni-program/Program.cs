// Nastavení purpurového písma na zeleném pozadí
Console.ForegroundColor = ConsoleColor.Magenta;
Console.BackgroundColor = ConsoleColor.Green;

Console.WriteLine("Tento text je purpurový na zeleném pozadí!");
// 1. Změna barvy pro důležité upozornění
Console.ForegroundColor = ConsoleColor.Red;

// 2. Samotný výpis
Console.WriteLine("CHYBA: Zadaná hodnota musí být větší než 0!");

// 3. Okamžitý návrat do výchozího stavu konzole
Console.ResetColor();
// Nastaví modré plátno pro celou konzoli
Console.BackgroundColor = ConsoleColor.Blue;
Console.ForegroundColor = ConsoleColor.White;

// Clear aplikuje barvu pozadí na celou plochu okna
Console.Clear();

Console.WriteLine("Celá obrazovka má modré pozadí s bílým textem.");

// Na konci nezapomeneme uvést konzoli do pořádku
Console.ResetColor();
Console.Write("Zadejte šířku: ");
int width;
while (!int.TryParse(Console.ReadLine(), out width) || width <= 0)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Write("Chyba! Zadejte kladné celé číslo: ");
    Console.ResetColor();
}
Console.ForegroundColor = ConsoleColor.Yellow;

for (int i = 1; i <= height; i++)
{
    for (int j = 1; j <= width; j++)
    {
        Console.Write("* ");
    }
    Console.WriteLine();
}

Console.ResetColor();
for (int i = 0; i < 8; i++)
{
    for (int j = 0; j < 8; j++)
    {
        if ((i + j) % 2 == 0)
        {
            Console.BackgroundColor = ConsoleColor.White;
        }
        else
        {
            Console.BackgroundColor = ConsoleColor.DarkGray;
        }

        Console.Write("  "); // Dvě mezery vytvoří čtvercové pole
    }
    Console.ResetColor();
    Console.WriteLine();
}
Console.ResetColor();
for (int i = 0; i < 8; i++)
{
    for (int j = 0; j < 8; j++)
    {
        if ((i + j) % 2 == 0)
        {
            Console.BackgroundColor = ConsoleColor.White;
        }
        else
        {
            Console.BackgroundColor = ConsoleColor.DarkGray;
        }

        Console.Write("  "); // Dvě mezery vytvoří čtvercové pole
    }
    Console.ResetColor();
    Console.WriteLine();
}
Console.ResetColor();
string again = "a";

while (again.ToLower() == "a");
{
    Console.Clear();
    Console.WriteLine("********************************");
    Console.WriteLine("***** Vykreslení obdélníku *****");
    Console.WriteLine("********************************");
    Console.WriteLine("********* Tomáš Žižka **********");
    Console.WriteLine("********************************");
    Console.WriteLine();

    // 1. Bezpečné načtení šířky s kontrolou na kladnou hodnotu
    Console.Write("Zadejte šířku obrazce (přirozené číslo): ");
    int width;
    while (!int.TryParse(Console.ReadLine(), out width) || width <= 0)
    {
        Console.Write("Šířka musí být celé kladné číslo větší než 0. Zadejte znovu: ");
    }

    // 2. Bezpečné načtení výšky s kontrolou na kladnou hodnotu
    Console.Write("Zadejte výšku obrazce (přirozené číslo): ");
    int height;
    while (!int.TryParse(Console.ReadLine(), out height) || height <= 0)
    {
        Console.Write("Výška musí být celé kladné číslo větší než 0. Zadejte znovu: ");
    }

    Console.WriteLine();
    Console.WriteLine($"Vykresluji obrazec o rozměrech {width} × {height}:");
    Console.WriteLine();

    // 3. Jádro algoritmu: Vnořený cyklus pro 2D rastr
    // Vnější cyklus počítá řádky (shora dolů)
    for (int i = 1; i <= height; i++)
    {
        // Vnitřní cyklus sází sloupce v aktuálním řádku (zleva doprava)
        for (int j = 1; j <= width; j++)
        {
            Console.Write("* ");
            System.Threading.Thread.Sleep(System.TimeSpan.FromMilliseconds(100)); // Efekt animace vykreslování
        }

        // Konec řádku -> přesun kurzoru na nový řádek
        Console.WriteLine();
    }

    // 4. Dotaz na opakování
    Console.WriteLine();
    Console.Write("Pro opakování programu stiskněte 'a' a potvrďte Enterem: ");
    again = Console.ReadLine() ?? "";
}   
// Vnější cyklus: i jde od 1 do zadané velikosti
for (int i = 1; i <= size; i++)
for (int i = 1; i= sizeof;)

{
    // Vnitřní cyklus: j se zastaví na hodnotě aktuálního řádku i!
    for (int j = 1; j <= i; j++)
    {
        Console.Write("* ");
    }
    Console.WriteLine(); // Odřádkování
}