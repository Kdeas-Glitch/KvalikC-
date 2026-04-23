using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Kvalik_2
{
    public class Food
    {
        private static List<Food> list = new List<Food>();  

        public string name;
        public double Belok;
        public double Uglevod;
        public double Q=0;
        public Food(string name, double Belok, double Uglevod)
        {
            this.name = name;
            this.Belok = Belok;
            this.Uglevod = Uglevod;
            GetQ();
        }

        public static void Clear()
        {
            list.Clear();
        }

        public static List<Food> GetList()
        {
            return list;
        }
        public bool add()
        {
            if (isValid())
            {
                list.Add(this);
                return true;

            }
            return false;
        }

        public static void RemoveAt(int[] Removes)
        {
            Array.Sort(Removes);
            if(Removes.Length > 0)
            {
                for(int i = (Removes.Length-1); i >=0; i--)
                {
                    if(Removes[i]!=-1)
                    list.RemoveAt(Removes[i]-1);
                }
            }
            
        }
        public static void RemoveAt(int Removes)
        {
            list.RemoveAt(Removes - 1);
        }
        public static double CountMiddleQ()
        {
            double summ = 0;
            foreach(Food f in list)
            {
                summ += f.GetQ();
            }
            return summ/list.Count-1;
        }
        public double GetQ()
        {
            if(isValid())
            Q = Uglevod * 8 + Belok * 5;
            return Q;
        }

        public string GetInfo()
        {
            return name + ": Belok=" + Belok + " Uglevod=" + Uglevod+" Q="+Q;
        }

        public bool isValid()
        {
            if (name != "" && Belok >= 0 && Uglevod > 0)
            {
                return true;
            }
            return false;
        }
    }
}
