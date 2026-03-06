using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Task
{
    public class CreditCard : PaymentMethod
    {
        public decimal CreditLimit { get; }
        public CreditCard(decimal b, decimal limit) : base(b) { CreditLimit = limit; }

        public override bool Charge(decimal amount)
        {
            if (Balance - amount < -CreditLimit) return false;
            SetBalance(Balance - amount); return true;
        }
    }
}
