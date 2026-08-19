using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Domain.Exceptions
{
    public class ResultException : Exception
    {
        public ErrorCode Code { get; }
        public ResultException(ErrorCode code, string message) : base(message)
        {
            Code = code;
        }
    }
}
