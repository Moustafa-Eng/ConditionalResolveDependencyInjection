using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConditionalResolve
{
    public class AustTaxCalculator : ITaxCalculator
    {
        public int CalculateTax()
        {
            return 42;
        }
    }

}
