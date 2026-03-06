using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Task
{
    public class DebitCard : PaymentMethod
    {
        public DebitCard(decimal b) : base(b) { }
    }
}
