using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDaily20261211
{
    public class InTheBackStock
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int ItemNumberFourDigits { get; set; }
        public string TypeOfItem { get; set; }
        public bool EatableYesOrNo { get; set; }
        public int Quantity { get; set; }
        public int ItemsInStock { get; set; }
        public bool Flammable { get; set; }
        public int ExpirationAfterNumberOfDays { get; set; }
    }
}
