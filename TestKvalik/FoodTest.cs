using Kvalik_2;
namespace TestKvalik
{
    public class FoodTest
    {
        [Fact]
        public void TestCreateFoodRight()
        {
            string name = "name";
            double Belok = 123;
            double Uglevod = 12;
            Food food = new Food(name,Belok, Uglevod);
            Assert.True(food.isValid());
        }
        [Fact]
        public void TestCreateFoodNotRightName()
        {
            string name = "";
            double Belok = 123;
            double Uglevod = 12;
            Food food = new Food(name, Belok, Uglevod);
            Assert.False(food.isValid());
        }
        [Fact]
        public void TestCreateFoodNotRightBelok()
        {
            string name = "";
            double Belok = -1;
            double Uglevod = 12;
            Food food = new Food(name, Belok, Uglevod);
            Assert.False(food.isValid());
        }
        [Fact]
        public void TestCreateFoodNotRightUglevod()
        {
            string name = "";
            double Belok = 123;
            double Uglevod = -12;
            Food food = new Food(name, Belok, Uglevod);
            Assert.False(food.isValid());
        }
        [Fact]
        public void TestAddFoodRight()
        {
            string name = "name";
            double Belok = 123;
            double Uglevod = 12;
            Food food = new Food(name, Belok, Uglevod);
            Assert.True(food.add());
        }
        [Fact]
        public void TestAddFoodNotRight()
        {
            string name = "";
            double Belok = 123;
            double Uglevod = 12;
            Food food = new Food(name, Belok, Uglevod);
            Assert.False(food.add());
        }
        [Fact]
        public void TestGetQRight()
        {
            string name = "123";
            double Belok = 123;
            double Uglevod = 12;
            double q = Uglevod * 8 + Belok * 5;
            Food food = new Food(name, Belok, Uglevod);
            Assert.Equal(food.GetQ(),q);
        }
        [Fact]
        public void TestGetQNotRight()
        {
            string name = "123";
            double Belok = 123;
            double Uglevod = -12;
            double q = 0;
            Food food = new Food(name, Belok, Uglevod);
            Assert.Equal(food.GetQ(), q);
        }

        [Fact]
        public void TestCountMiddleQ()
        {
            Thread.Sleep(50);
            Food.Clear();
            string name = "123";
            double Belok = 122;
            double Uglevod = 12;
            Food food = new Food(name, Belok, Uglevod);
            food.add();
            Food food1 = new Food(name, Belok, Uglevod);
            food1.add();
            Food food2 = new Food(name, Belok, Uglevod);
            food2.add();
            double summ = (food.GetQ()+food1.GetQ()+food2.GetQ())/3;
            Assert.Equal(summ-1,Food.CountMiddleQ());
        }



    }
}