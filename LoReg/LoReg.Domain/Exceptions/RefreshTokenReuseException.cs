using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Domain.Exceptions
{
    public class RefreshTokenReuseException : Exception
    {
        public RefreshTokenReuseException() : base("Refresh Token artıq istifadə edilib. Təhlükəsizlik səbəbindən bütün sessiyalar ləğv edildi.")
        {
            
        }
    }
}
