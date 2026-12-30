using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProject_CurrencyConverter
{
    public class FavoritesList
    {
        private List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();

        public bool Add(string from, string to)
        {
            Tuple<string, string> pair = new Tuple<string, string>(from, to);
            if (pairs.Contains(pair))
                return false;

            pairs.Add(pair);
            return true;
        }

        public void Remove(int index)
        {
            pairs.RemoveAt(index);
        }

        public void Clear()
        {
            pairs.Clear();
        }

        public List<Tuple<string, string>> GetPairs()
        {
            return pairs;
        }
    }
}
