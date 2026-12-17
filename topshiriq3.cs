using System;

public class Program
{
 public static void Main()
 {
  Console.WriteLine("1 dan 100 gacha bo'lgan sonni toping!");
  Random rnd = new Random();
  int maxfiy = rnd.Next(1, 101);
  int urinishlar = 0;

  while (true)
  {
   Console.Write("Taxminingiz: ");
   int taxmin = int.Parse(Console.ReadLine());
   urinishlar++;

   if (taxmin == maxfiy)
   {
    Console.WriteLine("Tabriklayman! " + urinishlar + " ta urinishda topdingiz.");
    break;
   }
   else if (taxmin < maxfiy)
   {
    Console.WriteLine("Kattaroq son kiriting.");
