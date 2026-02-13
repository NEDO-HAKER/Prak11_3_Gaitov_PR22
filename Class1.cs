using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prakt11_3_Gaitov
{
    class Robot
    {
        private int kollife_1;
        private int kollife_2;
        private int kollife_3;

        public int Kollife_1
        {
            get{ return kollife_1; }
            set{ kollife_1 = value; }
        }
        public int Kollife_2
        {
            get { return kollife_2; }
            set { kollife_2 = value; }
        }
        public int Kollife_3
        {
            get { return kollife_3; }
            set { kollife_3 = value; }
        }

        public void min(int a)
        {
            kollife_1 = a;
            kollife_1 = (int)kollife_1 / 2;
        }
    }
}
