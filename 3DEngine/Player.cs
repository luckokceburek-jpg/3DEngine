using System;
using System.Collections.Generic;
using System.Text;

namespace _3DEngine
{
    internal class Player
    {
        int[] _cords = new int[3];
        int _degree;
        public Player()
        {
            _cords = [0, 100, 0];
            _degree = 0;
        }
        public void SetDegree(int degree)
        {
            if (degree >= 360)
            {
                Rem360(degree);
            }
        }// Degrees only to sides not up or down
        void Rem360(int val)// recursion to set degrees form 0 to 360 so it is eaisier to work with them
        {
            val -= 360;
            if(val >=360)
            {
                Rem360(val);
            }
        }
        public int[] GetCords()
        {
            return _cords;
        }
        public void SetCords(int[] cords)
        {
            _cords = cords;
        }
        //Moving of characher each press of a key is 20
        public void MoveW()
        {
            _cords[0] += 20;
        }
        public void MoveS()
        {
            _cords[0] -= 20;
        }
        public void MoveA()
        {
            _cords[2] -= 20;
        }
        public void MoveD()
        {
            _cords[2] += 20;
        }
    }
}
