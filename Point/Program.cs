using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Point
{
	internal class Program
	{
		static void Main(string[] args)
		{
			//Point A;	//Ссылка на объект, причём пустая?
			Point A = new Point();
			A.X = 2;
			A.Y = 3;
			//A.SetX(2);
			//A.SetY(3);
			Console.WriteLine($"X = {A.X}, Y = {A.Y}");
			A.info();

			//Point B = A;	//ссылка!!! => два объекта с одинаковыми данными (полями)
			Point B = new Point(A);
			B.X *= 10;
			B.info();
			A.info();


			Point C = A + B;
			C.info();

		}
	}
}
