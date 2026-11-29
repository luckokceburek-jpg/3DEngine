using System;
using System.Collections.Generic;
using System.Text;

namespace _3DEngine
{
    internal class Field
    {
        Player _Player = new Player();
        List<Object> Objects = new List<Object>
        {
            new Object(new int[,] {{-100, 0, -100} , {100, 0, 100}})// Flat floor 
        };
        public void AddObj(int[,] cords)
        {
            Objects.Add(new Object(cords));
        }
        public void Draw()// fov will be 110 sideways and 90 up down need to calcualte when there are 2 degrees!!!
        {
            
        }

    }
}
