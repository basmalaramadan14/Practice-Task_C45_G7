using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Task
{
    public class PaymentMethod
    {
        private decimal balance;
        public decimal Balance => balance;
        public PaymentMethod(decimal initial) { balance = initial; }
        protected void SetBalance(decimal val) => balance = val;

        public virtual bool Charge(decimal amount)
        {
            if (amount > balance) return false;
            balance -= amount; return true;
        }
    }
}
