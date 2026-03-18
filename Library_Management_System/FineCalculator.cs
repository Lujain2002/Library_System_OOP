using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class FineCalculator : IFineCalculator
    {
        public double CalculateFine(int daysLate)
        {
            return daysLate * 2; 
        }
    }
}
