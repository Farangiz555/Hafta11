using System;

string[] kunlar = { "Dushanba", "Seshanba", "Chorshanba" };

string[][] vazifalar = new string[3][];
vazifalar[0] = new string[] { "Matematika", "Dasturlash" };
vazifalar[1] = new string[] { "Fizika" };
vazifalar[2] = new string[] { "Ingliz tili", "Tarix", "Jismoniy tarbiya" };

for (int i = 0; i < vazifalar.Length; i++)
{
    Console.WriteLine($"{kunlar[i]}: {vazifalar[i].Length} ta vazifa");
}
