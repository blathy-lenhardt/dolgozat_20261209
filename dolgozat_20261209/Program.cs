using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace dolgozat_20261209
{
	internal class Program
	{
		static void Main(string[] args)
		{
			// 1. feladat: Készítsen számkitaláló programot! A gép véletlenszerűen találjon ki egy számot 1 és 100 között!
			//	A felhasználótól kérjen be tippeket, és mondja meg, hogy a gondolt szám a tipptől nagyobb-e vagy kisebb!
			//	A tippelés addig megy, amíg a felhasználó el nem találta a megadott számot. Írja ki azt is, hogy hány tippelésből sikerült eltalálni a számot,
			//	majd értékelje mennyire volt ügyes a felhasználó (pl. Ügyes vagy!, Legközelebb pontosabban!, Ezt még gyakorold! - a tartomány tetszőleges)!
			Console.WriteLine("1. feladat");
			Random rnd = new Random();
			byte randomNum = (byte)rnd.Next(1, 101);
			byte tipp = 0;
			uint tippekNum = 0;
			while (tipp != randomNum)
			{
				Console.Write("Adja meg a tippjét (1-100): ");
				tipp = Convert.ToByte(Console.ReadLine());
				tippekNum++;
				if (tipp < randomNum)
				{
					Console.WriteLine("A gondolt szám nagyobb!");
				} else if (tipp > randomNum)
				{
					Console.WriteLine("A gondolt szám kisebb!");
				}
			}
			Console.WriteLine("Eltaláltad, a gondolt szám {0} volt. {1} tippből találtad el!", randomNum, tippekNum);
			if (tippekNum <= 5)
			{
				Console.WriteLine("Ügyes vagy!");
			}
			else if (tippekNum <= 10)
			{
				Console.WriteLine("Legközelebb pontosabban!");
			}
			else
			{
				Console.WriteLine("Ezt még gyakorold!");
			}
		}
	}
}
