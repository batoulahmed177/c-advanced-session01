using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Pair<TKey,TValue>
    {
       private TKey key;
        private TValue value;
        public TKey Key{ get; set; }
        public TValue Value { get; set; }
        public Pair(TKey K,TValue V)
                {
            key = K;
            value = V;
                }
        

    }
}
