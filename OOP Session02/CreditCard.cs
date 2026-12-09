using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session02
{
    internal class CreditCard: PaymentMethod
    {
        public decimal CreditLimit { get; }

        public CreditCard(decimal initialBalance, decimal creditLimit) : base(initialBalance)
        {
            CreditLimit = creditLimit >= 0 ? creditLimit : 0m;
        }

        public override bool Charge(decimal amount)
        {
            if (amount <= 0)
                return false;

            decimal newBalance = Balance - amount;
            if (newBalance < -CreditLimit)
                return false;

            Balance = newBalance;
            return true;
        }
    }
}
