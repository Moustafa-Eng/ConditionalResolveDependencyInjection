using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConditionalResolve
{
    public class EuropTaxCalculator : ITaxCalculator
    {
        public int CalculateTax()
        {
            return 24;
        }
    }
}
