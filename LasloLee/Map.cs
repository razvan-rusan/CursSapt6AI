using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.CompilerServices;

namespace LasloLee
{
    public class Map
    {
        private int[,] map;
        private static readonly char[] separator = [' '];

        

        public int N { 
            get {
                return map.GetLength(0);
            } 
        }

        public int M
        {
            get
            {
                return map.GetLength(1);
            }
        }
        public int this[int i, int j]
        {
            get
            {
                return map[i, j];
            }
            set
            {
                map[i, j] = value;
            }
        }

        public void Load(string FileName)
        {
            TextReader load = new StreamReader(FileName);
            string buffer;
            List<String> data = new List<string>();
            while ((buffer = load.ReadLine()) != null) {
                data.Add(buffer);
            }
            load.Close();
            int n = data.Count;
            int m = data[0].Split(separator, StringSplitOptions.RemoveEmptyEntries).Length;
            map = new int[n, m];
            for (int i = 0; i < n; i++) {
                string[] line = data[i].Split(separator, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < m; j++) {
                    map[i, j] = -1 * int.Parse(line[j]);
                }
            }
        }

        public List<String> View()
        {
            List<String> result = new List<string>();
            int n = map.GetLength(0);
            int m = map.GetLength(1);
            for (int i = 0; i < n; i++) {
                StringBuilder line = new StringBuilder();
                for (int j = 0; j < m; j++) {
                    line.Append(map[i, j].ToString() + " ");
                }
                result.Add(line.ToString().Trim());
            }
            return result;
        }
    }
}
