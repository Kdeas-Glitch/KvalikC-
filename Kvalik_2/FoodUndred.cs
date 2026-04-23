using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kvalik_2
{
    public class FoodUndred:Food
    {
        public double P;
        public double Qp=0;
        public FoodUndred(string _name,double Belok,double Uglevod,double p):base(_name,Belok,Uglevod)
        {
            P = p;
            name= _name;
            this.Belok = Belok;
            this.Uglevod = Uglevod;
            GetQ();
        }

        public new bool isValid()
        {
            if (name != "" && Belok >= 0 && Uglevod > 0&&P>0)
            {
                return true;
            }
            return false;
        }

        public string GetInfo()
        {
            return name + ": Belok=" + Belok + " Uglevod=" + Uglevod+" P="+P+" Qp="+Qp;
        }
        public new double GetQ()
        {
            if (isValid())
            {
                Q = Uglevod * 8 + Belok * 5;
                if (P <= 20)
                {
                    Qp = Q * 1.2 + P * 9;
                    return Qp;
                }
                else
                {
                    Qp = Q * 1.5 + P * 10;
                }
            }
            return Qp;
        }
    }
}
