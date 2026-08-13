using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Domain.Exceptions
{
    public class UsernameAlreadyExistsException : Exception
    {
        public UsernameAlreadyExistsException(string username) : base($"'{username}' istifadəçi adı artıq götürülüb. Zəhmət olmasa başqa bir ad seçin.") 
        {
            
        }
    }
}
