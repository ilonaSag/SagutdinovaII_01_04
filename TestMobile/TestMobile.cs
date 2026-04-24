using SagutdinovaII_01_04;
namespace TestMobile
{
    [TestClass]
    public class TestMobile
    {
        //тест на расчет качества объекта
        [TestMethod]
        public void TestCorrect_Q()
        {
            Mobile mobile = new Mobile("мтс", 2, 100);
            double rez = mobile.Q();
            double ex = 5000;
            Assert.AreEqual(ex, rez);
        }
        //тест на расчет качества объекта
        [TestMethod]
        public void TestCorrect_Average()
        {
            Mobile mobile = new Mobile("мтс", 2, 100);
            double rez = Mobile.Average();
            double ex = 0;
            Assert.AreEqual(ex, rez);
        }
        //тест на то что информация об объекте выводится
        [TestMethod]
        public void TestCorrect_Info()
        {
            Mobile mobile = new Mobile("мтс", 2, 100);
            string rez = mobile.Info();
            string ex = $"Имя оператора: мтс, стоимость разговора 1 минуту 2, площадь покрытия: 100";
            Assert.AreEqual(ex, rez);
        }
        //тест если имя пустое
        [TestMethod]
        public void TestError_isValid_1()
        {
            Mobile mobile = new Mobile("", 2, 100);
            bool rez = mobile.isValid();
            bool ex = false;
            Assert.AreEqual(ex, rez);
        }
        //тест если имя пустое в классе потомке
        [TestMethod]
        public void TestError_isValid_1_Child()
        {
            MobileChild mobile = new MobileChild("", 2, 100,true);
            bool rez = mobile.isValid();
            bool ex = false;
            Assert.AreEqual(ex, rez);
        }
        //тест если стоимость разговора 1 минуту меньше 0 cв классе потомке
        [TestMethod]
        public void TestError_isValid_2_Child()
        {
            MobileChild mobile = new MobileChild("ваыва", -2, 100, true);
            bool rez = mobile.isValid();
            bool ex = false;
            Assert.AreEqual(ex, rez);
        }
        //тест если площадь покрытия меньше 0 в классе потомке
        [TestMethod]
        public void TestError_isValid_3_Child()
        {
            MobileChild mobile = new MobileChild("ваыва", 2, -100, true);
            bool rez = mobile.isValid();
            bool ex = false;
            Assert.AreEqual(ex, rez);
        }
        //тест если стоимость разговора 1 минуту меньше 0
        [TestMethod]
        public void TestError_isValid_2()
        {
            Mobile mobile = new Mobile("", -1, 100);
            bool rez = mobile.isValid();
            bool ex = false;
            Assert.AreEqual(ex, rez);
        }
        //тест если площадь покрытия меньше 0
        [TestMethod]
        public void TestError_isValid_3()
        {
            Mobile mobile = new Mobile("", 2, -1);
            bool rez = mobile.isValid();
            bool ex = false;
            Assert.AreEqual(ex, rez);
        }
        //тест если все хорошо
        [TestMethod]
        public void TestCorrect_isValid()
        {
            Mobile mobile = new Mobile("мтс", 2, 2);
            bool rez = mobile.isValid();
            bool ex = true;
            Assert.AreEqual(ex, rez);
        }
        //тест на рассчет qp
        [TestMethod]
        public void TestCorrect_Qp_1()
        {
            MobileChild mobile = new MobileChild("мтс", 2, 2, true);
            double rez = mobile.Qp();
            double ex = 100;
            Assert.AreEqual(ex, mobile.Q());
        }
        //тест на рассчет qp
        [TestMethod]
        public void TestCorrect_Qp_2()
        {
            MobileChild mobile = new MobileChild("мтс", 2, 2,false);
            double rez = mobile.Qp();
            double ex = 100;
            Assert.AreEqual(ex, mobile.Q());
        }
    }
}