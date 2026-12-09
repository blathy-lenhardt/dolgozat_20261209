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
			
			/* 2. feladat: Írjon programot, ami beolvas egy egész számot, majd addig von ki belőle 5-ött, amíg ötnél kisebb nem lesz az eredmény.
			 *	Írja ki ezek után a öttelel való maradékos osztását a számnak.
				Például:
					Kérek egy egész számot: 16
					16 = 3 * 5 + 1
			*/
			Console.WriteLine("2. feladat");
			int szam;
			Console.Write("Kérek egy egész számot: ");
			szam = Convert.ToInt32(Console.ReadLine());
			int szamOriginal = szam;
			int i = 0;
			while (szam >= 5)
			{
				szam -= 5;
				i++;
			}
			Console.WriteLine("{0} = {1} * 5 + {2}", szamOriginal, i, szam);

			// 3. feladat: Készítsen programot, amely addig kér be számokat, amíg -30 és 30 közé nem esik egy szám!
			Console.WriteLine("3. feladat");
			int szam3;
			do
			{
				szam3 = Convert.ToInt32(Console.ReadLine());
			} while (szam3 < -30 || szam3 > 30);

			// 4. feladat: Állítson elő véletlenszerűen 10 egész számot a [-40,60]-ból,
			//	és írja ki a képernyőre egymás mellé 5 karakternyi helyet lefoglalva a számoknak!
			Console.WriteLine("4. feladat");
			for (int j = 0; j < 10; j++)
			{
				Console.Write("{0,5}", rnd.Next(-40, 61));
			}
			Console.WriteLine();

			// 5. feladat: Írjon programot, mely beolvas egy pozitív egész számot, és megmondja, hogy tökéletes szám-e! (Ilyen szám pl. a 6, mert 6 = 1 + 2 + 3)
			Console.Write("5. feladat\nAdjon meg egy pozitív egész számot: ");
			uint szam5 = Convert.ToUInt32(Console.ReadLine());
			uint osztokOsszege = 0;
			for (uint k = 1; k <= (szam5/2);k++)
			{
				if (szam5 % k == 0) {
					osztokOsszege += k;
				}
			}
			if (osztokOsszege == szam5)
			{
				Console.WriteLine("A {0} tökéletes szám!", szam5);
			}
			else
			{
				Console.WriteLine("A {0} nem tökéletes szám!", szam5);
			}
		}
	}
}
