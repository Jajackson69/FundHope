using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeShared
{
    public class ListBoxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }

        public override string ToString() //keep for naming convention
        {
            return Text; 
        }
    }
}
