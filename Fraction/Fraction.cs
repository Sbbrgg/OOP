using System;

namespace Fraction
{
	public class Fraction
	{
		private int integer;
		private int numerator;
		private int denominator;

		public int Integer
		{
			get { return integer; }
			set { integer = value; }
		}

		public int Numerator
		{
			get { return numerator; }
			set { numerator = value; }
		}

		public int Denominator
		{
			get { return denominator; }
			set { denominator = value == 0 ? 1 : value; }
		}

		public Fraction()
		{
			Integer = 0;
			Numerator = 0;
			Denominator = 1;
			Console.WriteLine($"DefaultConstructor:\t{this.GetHashCode()}");
		}

		public Fraction(int integer)
		{
			Integer = integer;
			Numerator = 0;
			Denominator = 1;
			Console.WriteLine($"SingleArgumentConstructor:\t{this.GetHashCode()}");
		}

		public Fraction(double decimalValue)
		{
			decimalValue += 1e-10;
			Integer = (int)decimalValue;
			decimalValue -= Integer;
			Denominator = (int)1e+9;
			Numerator = (int)(decimalValue * Denominator);
			Reduce();
			Console.WriteLine($"DecimalToFractionConstructor:{this.GetHashCode()}");
		}

		public Fraction(int numerator, int denominator)
		{
			Integer = 0;
			Numerator = numerator;
			Denominator = denominator;
			Reduce();
			Console.WriteLine($"Constructor:\t{this.GetHashCode()}");
		}

		public Fraction(int integer, int numerator, int denominator)
		{
			Integer = integer;
			Numerator = numerator;
			Denominator = denominator;
			Reduce();
			Console.WriteLine($"Constructor:\t{this.GetHashCode()}");
		}

		public Fraction(Fraction other)
		{
			Integer = other.Integer;
			Numerator = other.Numerator;
			Denominator = other.Denominator;
			Console.WriteLine($"CopyConstructor:\t{this.GetHashCode()}");
		}

		//						Операторы
		public static Fraction operator *(Fraction left, Fraction right)
		{
			left.ToImproper();
			right.ToImproper();
			return new Fraction(
				left.Numerator * right.Numerator,
				left.Denominator * right.Denominator
			).ToProper();
		}
		public static Fraction operator /(Fraction left, Fraction right)
		{
			left.ToImproper();
			right.ToImproper();
			return new Fraction
				(
					left.Numerator * right.Denominator,
					left.Denominator * right.Numerator
				).ToProper();
		}
		public static Fraction operator+(Fraction left, Fraction right)
		{
			left.ToImproper();
			right.ToImproper();
			int commonDenominator = left.Denominator * left.Denominator;
			int newNumerator = left.Numerator * right.Denominator + right.Numerator * left.Denominator;
			return new Fraction(newNumerator, commonDenominator).ToProper();
		}
		public static Fraction operator-(Fraction left, Fraction right)
		{
			left.ToImproper();
			right.ToImproper();

			int commonDenominator = left.Denominator * left.Denominator;
			int newNumerator = left.Numerator * right.Denominator - right.Numerator * left.Denominator;
			return new Fraction(newNumerator, commonDenominator).ToProper();
		}
		public static bool operator ==(Fraction left, Fraction right)
		{
			if (ReferenceEquals(left, null) && ReferenceEquals(right, null)) return true;
			if (ReferenceEquals(left, null) || ReferenceEquals(right, null)) return false;

			left.ToImproper();
			right.ToImproper();
			return left.Numerator * right.Denominator == right.Numerator * left.Denominator;
		}

		public static bool operator !=(Fraction left, Fraction right)
		{
			return !(left == right);
		}

		public static bool operator >(Fraction left, Fraction right)
		{
			left.ToImproper();
			right.ToImproper();
			return left.Numerator * right.Denominator > right.Numerator * left.Denominator;
		}

		public static bool operator <(Fraction left, Fraction right)
		{
			left.ToImproper();
			right.ToImproper();
			return left.Numerator * right.Denominator < right.Numerator * left.Denominator;
		}

		public static bool operator >=(Fraction left, Fraction right)
		{
			return !(left < right);
		}

		public static bool operator <=(Fraction left, Fraction right)
		{
			return !(left > right);
		}

		public static Fraction operator ++(Fraction fraction)
		{
			fraction.Integer++;
			return fraction;
		}

		public static Fraction operator --(Fraction fraction)
		{
			fraction.Integer--;
			return fraction;
		}

		//						Преобразование
		public static explicit operator int(Fraction fraction)
		{
			fraction.ToImproper();
			return fraction.Numerator / fraction.Denominator;
		}

		public static explicit operator double(Fraction fraction)
		{
			return fraction.Integer + (double)fraction.Numerator / fraction.Denominator;
		}

		//						Методы
		public Fraction ToImproper()
		{
			Numerator += Integer * Denominator;
			Integer = 0;
			return this;
		}

		public Fraction ToProper()
		{
			Integer += Numerator / Denominator;
			Numerator %= Denominator;
			return this;
		}

		private int Gcd(int a, int b)
		{
			while (b != 0)
			{
				int temp = b;
				b = a % b;
				a = temp;
			}
			return a;
		}

		public Fraction Reduce()
		{
			int divisor = Gcd(Numerator, Denominator);
			Numerator /= divisor;
			Denominator /= divisor;
			return this;
		}

		public void Print()
		{
			if (Integer != 0) Console.Write(Integer);
			if (Numerator != 0)
			{
				if (Integer != 0) Console.Write("(");
				Console.Write($"{Numerator}/{Denominator}");
				if (Integer != 0) Console.Write(")");
			}
			else if (Integer == 0) Console.Write(0);
			Console.WriteLine();
		}
	}
}