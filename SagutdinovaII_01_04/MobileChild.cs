using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SagutdinovaII_01_04
{
    public class MobileChild :Mobile
    {
        private bool p; //наличие платы за каждое соединение
        public bool P { get; set; }
        //констурктор класса
        public MobileChild(string name, double countMin, double area, bool p) : base (name, countMin, area)
        {
            P = p;
        }
        //перегрузка метода, который проверяет корректность значений
        public override bool isValid()
        {
            if (!(base.isValid())) return false;
            if (P == null) return false;
            return true;
        }
        //метод определяющий качество объекта
        public double Qp()
        {
            if (P) return 0.7 * Q();
            else return 1.5 * Q();
        }
    }
}
