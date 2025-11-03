using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LasloLee
{
    public class TreeData
    {
        public int l, c, v;
        public TreeData(int line, int column, int value)
        {
            l = line;
            c = column;
            v = value;
        }

        public TreeData() { }

        public String View()
        {
            return "[" + l.ToString() + " " + c.ToString() + " " + v.ToString() + "]";
        }
    }

    public class Queue
    {
        TreeData[] data;

        public Boolean IsEmpty()
        {
            return data.Length == 0;
        }

        public Queue()
        {
            data = new TreeData[0];
        }

        public void Push(TreeData T)
        {
            TreeData[] tmp = new TreeData[data.Length + 1];
            for (int i = 0; i < data.Length; i++)
            {
                tmp[i + 1] = data[i];
            }
            tmp[0] = T;
            data = tmp;
        }
        public TreeData Pop()
        {
            TreeData tor = data[data.Length - 1];
            TreeData[] tmp = new TreeData[data.Length - 1];
            for (int i = 0; i < data.Length - 1; i++)
            {
                tmp[i] = data[i];
            }            
            data = tmp;
            return tor;
        }

        public String View()
        {
            string tor = "[ ";
            foreach (TreeData td in data)
            {
                tor += td.View() + " ";
            }
            tor += "]";
            return tor;
        }
    }
}
