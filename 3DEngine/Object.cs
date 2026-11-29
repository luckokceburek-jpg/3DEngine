using System;
using System.Collections.Generic;
using System.Text;

namespace _3DEngine
{
    internal class Object
    {
        int[,] _cords = new int[2,3]; // For know objects are only rectangular parallelepiped( need to add triangales parallelepiped with different degrees and ball
        public Object(int[,] cords)
        {
            _cords = cords;
        }
    }
}
