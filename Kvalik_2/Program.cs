
using Kvalik_2;
using System.Reflection.Metadata;

while (true)
{
    Console.WriteLine("a-add Food");
    Console.WriteLine("AU-add UnderFood");
    Console.WriteLine("d-delete");
    Console.WriteLine("s-ShowAll");
    string command = Console.ReadLine();
    if(command == "a")
    {
        Console.WriteLine("Enter name:");
        string name = Console.ReadLine();
        if (string.IsNullOrEmpty(name))
        {
            while (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Not Right Name");
                Console.WriteLine("Enter name:");
                name = Console.ReadLine();
            }
        }

        Console.WriteLine("Enter Belok:");
        string belok = Console.ReadLine();
        if(!double.TryParse(belok,out _))
        {
            while (!double.TryParse(belok, out _))
            {
                Console.WriteLine("Not Right Belok");
                Console.WriteLine("Enter Belok:");
                belok = Console.ReadLine();
            }
        }
        Console.WriteLine("Enter Uglevod:");
        string Uglevod = Console.ReadLine();
        if (!double.TryParse(Uglevod, out _))
        {
            while (!double.TryParse(Uglevod, out _))
            {
                Console.WriteLine("Not Right Uglevod");
                Console.WriteLine("Enter Uglevod:");
                Uglevod = Console.ReadLine();
            }
        }
        Food food = new Food(name,Convert.ToDouble(belok),Convert.ToDouble(Uglevod));
        if (food.add())
        {
            Console.WriteLine("Added Food");
        }
        else
        {
            Console.WriteLine("Not Right Data Not added");
        }
    }
    if (command == "AU")
    {
        Console.WriteLine("Enter name:");
        string name = Console.ReadLine();
        if (string.IsNullOrEmpty(name))
        {
            while (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Not Right Name");
                Console.WriteLine("Enter name:");
                name = Console.ReadLine();
            }
        }

        Console.WriteLine("Enter Belok:");
        string belok = Console.ReadLine();
        if (!double.TryParse(belok, out _))
        {
            while (!double.TryParse(belok, out _))
            {
                Console.WriteLine("Not Right Belok");
                Console.WriteLine("Enter Belok:");
                belok = Console.ReadLine();
            }
        }
        Console.WriteLine("Enter Uglevod:");
        string Uglevod = Console.ReadLine();
        if (!double.TryParse(Uglevod, out _))
        {
            while (!double.TryParse(Uglevod, out _))
            {
                Console.WriteLine("Not Right Uglevod");
                Console.WriteLine("Enter Uglevod:");
                Uglevod = Console.ReadLine();
            }
        }
        Console.WriteLine("Enter P:");
        string P = Console.ReadLine();
        if (!double.TryParse(P, out _))
        {
            while (!double.TryParse(P, out _))
            {
                Console.WriteLine("Not Right Uglevod");
                Console.WriteLine("Enter P:");
                P = Console.ReadLine();
            }
        }
        FoodUndred food = new FoodUndred(name, Convert.ToDouble(belok), Convert.ToDouble(Uglevod),Convert.ToDouble(P));
        if (food.add())
        {
            Console.WriteLine("Added FoodUderer");
        }
        else
        {
            Console.WriteLine("Not Right Data Not Added");
        }
    }
    if (command == "s")
    {
        foreach(var food in Food.GetList())
        {
            if(food is FoodUndred)
            {
                FoodUndred f = (FoodUndred)food;
                Console.WriteLine(f.GetInfo());
            }
            else
                Console.WriteLine(food.GetInfo());
        }
    }
    if(command == "d")
    {
        int id=1;
        foreach (var food in Food.GetList())
        {
            if (food is FoodUndred)
            {
                FoodUndred f = (FoodUndred)food;
                Console.Write($"{id}: ");
                Console.WriteLine(f.GetInfo());
            }
            else
            {
                Console.Write($"{id}: ");
                Console.WriteLine(food.GetInfo());
            }
            id++;
        }
        bool right = true;
        Console.WriteLine("d-deleteOne");
        Console.WriteLine("dm-deleteMany");
        string dcomm = Console.ReadLine();
        if(dcomm == "d")
        {
            Console.WriteLine("Enter Id:");
            string sid = Console.ReadLine();
            if (!int.TryParse(sid, out _))
            {
                while (!int.TryParse(sid, out _))
                {
                    Console.WriteLine("Not Right Id q-leave");
                    sid = Console.ReadLine();
                    if (sid == "q")
                    {
                        right = false;
                        break;
                    }
                }
            }
            if (right)
            {
                Food.RemoveAt(Convert.ToInt32(sid));
            }
        }
        if(dcomm == "dm")
        {
            Console.WriteLine("Enter Count:");
            string sid = Console.ReadLine();
            if (!int.TryParse(sid, out _))
            {
                while (!int.TryParse(sid, out _))
                {
                    Console.WriteLine("Not Right count q-leave");
                    sid = Console.ReadLine();
                    if (sid == "q")
                    {
                        right = false;
                        break;
                    }
                }
            }
            if (right)
            {
                int[] ids = new int[Convert.ToInt32(sid)];
                for(int i = 0; i < Convert.ToInt32(sid); i++)
                {
                    Console.WriteLine("Enter Id:");
                    string idstr = Console.ReadLine();
                    if (!int.TryParse(idstr, out _))
                    {
                        Console.WriteLine("Not Right Id");
                    }
                    else
                        ids[i] = Convert.ToInt32(idstr);
                }
                int j=0;
                foreach(int a in ids)
                {
                    if (a == 0)
                    {
                        ids[j] = -1;
                    }
                    j++;
                }
                Food.RemoveAt(ids);
                Console.WriteLine("deleted");
            }
        }
    }
}
