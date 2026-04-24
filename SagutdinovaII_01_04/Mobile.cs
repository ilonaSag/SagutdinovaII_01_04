using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SagutdinovaII_01_04
{
    public class Mobile
    {
        private string name; //имя оператора
        private double countMin; //стоимость 1 минуты разговора
        private double area; //площадь покрытия
        public string Name { get; set; }
        public double CountMin { get; set; }
        public double Area { get; set; }
        //конструктор класса
        public Mobile(string name, double countMin, double area)
        {
            Name = name;
            CountMin = countMin;
            Area = area;
        }
        //метод, который определеяет функцию обхектиа
        public double Q()
        {
            return 100 * Area / CountMin;
        }
        //метод вывода иформации об объекте
        public string Info()
        {
            return $"Имя оператора: {Name}, стоимость разговора 1 минуту {CountMin}, площадь покрытия: {Area}";
        }
        //метод для проверки корректности значений
        public virtual bool isValid()
        {
            if (Name == "") return false;
            if (Area < 0) return false;
            if (CountMin < 0) return false;
            return true;
        }
        //статический приватный список
        private static List<Mobile> listBase = new List<Mobile>();
        //метод добавления в список
        public void Add(Mobile obj)
        {
            if (obj != null && obj.isValid())
            {
                listBase.Add(obj);
            }
        }
        public static void ShowList()
        {
            foreach(var item in listBase)
            {
                Console.WriteLine(item.Info());
            }
        }
        //метод удаления одного объекта
        public static void RemoveAt(int index)
        {
            if (index >= 0 && index < listBase.Count)
            {
                listBase.RemoveAt(index);
            }
        }
        //метод удаления нескольких объектов
        public static void RemoveAt(int[] indicies)
        {
            foreach (int index in indicies)
            {
                if (index >= 0 && index < listBase.Count)
                {
                    listBase.RemoveAt(index);
                }
            }
        }
        //расчет среднего
        public static double Average()
        {
            if (listBase.Count==0) return 0;
            double sum = 0;
            foreach (var item in listBase)
            {
                sum += item.Q();
            }
            return sum / listBase.Count;
        }
    }
}
