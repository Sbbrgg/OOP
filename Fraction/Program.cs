using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fraction
{
	internal class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Testing Fraction class:");

			Fraction A = new Fraction();
			Console.Write("A = "); A.Print();

			Fraction B = new Fraction(5);
			Console.Write("B = "); B.Print();

			Fraction C = new Fraction(1, 2);
			Console.Write("C = "); C.Print();

			Fraction D = new Fraction(2, 3, 4);
			Console.Write("D = "); D.Print();

			Fraction E = new Fraction(3.14);
			Console.Write("E (3.14) = "); E.Print();

			// Test operations
			Fraction F = new Fraction(1, 2);
			Fraction G = new Fraction(1, 3);
			Fraction product = F * G;
			Console.Write($"\n{F} * {G} = "); product.Print();

			// Test comparison
			Console.WriteLine($"\n{F} == {G}: {F == G}");
			Console.WriteLine($"{F} > {G}: {F > G}");
			Console.WriteLine($"{F} < {G}: {F < G}");

			// Test increment
			Fraction H = new Fraction(1, 1, 2);
			Console.Write($"\nH before increment: {H}");
			H++;
			Console.Write($"H after increment: {H}");

			// Test type conversion
			Fraction I = new Fraction(7, 2);
			int intValue = (int)I;
			double doubleValue = (double)I;
			Console.WriteLine($"\nFraction {I} as int: {intValue}, as double: {doubleValue}");

			// Test improper/proper conversion
			Fraction J = new Fraction(3, 7, 4);
			Console.Write($"\nOriginal: {J}");
			J.ToProper();
			Console.Write($"ToProper: {J}");
			J.ToImproper();
			Console.Write($"ToImproper: {J}");

			Console.ReadLine();
		}
	}
}
