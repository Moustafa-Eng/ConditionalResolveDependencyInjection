using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConditionalResolve
{
    public class Purchase
    {
        private readonly Func<UserLocations, ITaxCalculator> _accessor;

        public Purchase(Func<UserLocations, ITaxCalculator> accessor)
        {
            _accessor = accessor;
        }
        public int Checkout(UserLocations userLocation)
        {
           var taxCalculator = _accessor(userLocation);
            return taxCalculator.CalculateTax();
        }
    }
}
