using Kvalik_2;
namespace TestKvalik
{
    public class FoodUnderTest
    {
        [Fact]
        public void TestCreateFoodUnderRight()
        {
            string name = "name";
            double Belok = 123;
            double Uglevod = 12;
            double p = 12;
            FoodUndred food = new FoodUndred(name, Belok, Uglevod,p);
            Assert.True(food.isValid());
        }
        [Fact]
        public void TestCreateFoodUnderNotRightName()
        {
            string name = "";
            double Belok = 123;
            double Uglevod = 12;
            double p = 12;
            FoodUndred food = new FoodUndred(name, Belok, Uglevod, p);
            Assert.False(food.isValid());
        }
        [Fact]
        public void TestCreateFoodUnderNotRightBelok()
        {
            string name = "123";
            double Belok = -123;
            double Uglevod = 12;
            double p = 12;
            FoodUndred food = new FoodUndred(name, Belok, Uglevod, p);
            Assert.False(food.isValid());
        }
        [Fact]
        public void TestCreateFoodUnderNotRightUglevod()
        {
            string name = "123";
            double Belok = 123;
            double Uglevod = -12;
            double p = 12;
            FoodUndred food = new FoodUndred(name, Belok, Uglevod, p);
            Assert.False(food.isValid());
        }


        [Fact]
        public void TestCreateFoodUnderNotRightP()
        {
            string name = "123";
            double Belok = 123;
            double Uglevod = 12;
            double p = -12;
            FoodUndred food = new FoodUndred(name, Belok, Uglevod, p);
            Assert.False(food.isValid());
        }

        [Fact]
        public void TestAddFoodUnderRight()
        {
            string name = "123";
            double Belok = 123;
            double Uglevod = 12;
            double p = 12;
            FoodUndred food = new FoodUndred(name, Belok, Uglevod, p);
            Assert.True(food.add());
        }

        [Fact]
        public void TestAddFoodUnderNotRight()
        {
            string name = "123";
            double Belok = 123;
            double Uglevod = -12;
            double p = -12;
            FoodUndred food = new FoodUndred(name, Belok, Uglevod, p);
            Assert.False(food.add());
        }

        [Fact]
        public void TestFoodUnderGetQ()
        {
            string name = "123";
            double Belok = 123;
            double Uglevod = 12;
            double p = 12;
            double qp = 0;
            double Q = Uglevod * 8 + Belok * 5;
            qp = Q * 1.2 + p * 9;
            FoodUndred food = new FoodUndred(name, Belok, Uglevod, p);
            Assert.Equal(qp,food.GetQ());
        }
        [Fact]
        public void TestFoodUnderGetQNotRight()
        {
            string name = "123";
            double Belok = 123;
            double Uglevod = 12;
            double p = -12;
            double qp = 0;
            double Q = Uglevod * 8 + Belok * 5;
            qp = 0;
            FoodUndred food = new FoodUndred(name, Belok, Uglevod, p);
            Assert.Equal(qp, food.GetQ());
        }

    }
}