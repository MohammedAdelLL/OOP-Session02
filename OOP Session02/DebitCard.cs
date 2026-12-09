using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session02
{
    internal class DebitCard: PaymentMethod
    {
        public DebitCard(decimal initialBalance) : base(initialBalance)
        {
        }
    }
}
