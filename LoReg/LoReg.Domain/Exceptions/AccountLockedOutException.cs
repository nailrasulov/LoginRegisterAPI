using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Domain.Exceptions
{
    public class AccountLockedOutException : Exception
    {
        public AccountLockedOutException() : base("Çoxsaylı yanlış cəhd! Hesabınız 15 dəqiqəlik bloklandı.")
        {
            
        }
    }
}
