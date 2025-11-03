using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LasloLee
{
    internal class Entity
    {
        Point mapLocation;
        Point target;
        List<PointF> GetLeePath(Map map)
        {
            int[,] T = new int[map.N, map.M];
            for (int i = 0; i < map.N; i++)
                for (int j = 0; j < map.M; j++)
                    T[i, j] = map[i, j];
            List<PointF> tor = new List<PointF>();
            Queue A = new Queue();
            T[mapLocation.X, mapLocation.Y] = 1;
            A.Push(new TreeData(mapLocation.X, mapLocation.Y, 1));
            do
            {
                TreeData tmp = A.Pop();
                if (tmp.l - 1 >= 0)
                {
                    if (T[tmp.l - 1, tmp.c] == 0)
                    {
                        T[tmp.l - 1, tmp.c] = tmp.v + 1;
                        A.Push(new TreeData(tmp.l - 1, tmp.c, tmp.v + 1));
                    }
                }
                //To Be Continued
            } while (!A.IsEmpty());
            tor.Add(mapLocation);
            return tor;
        }
    }
}
