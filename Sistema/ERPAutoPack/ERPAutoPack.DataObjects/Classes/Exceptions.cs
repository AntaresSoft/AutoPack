using AntaresSoft;
using System;

namespace ERPAutoPack.DataObjects.Exceptions
{
    [Serializable]
    public class ASAfterSelladoException : ASSafeMessageException
    {
        public ASAfterSelladoException() : base() { }
        public ASAfterSelladoException(string message) : base(message) { }
        public ASAfterSelladoException(string message, Exception inner) : base(message, inner) { }
        protected ASAfterSelladoException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }
}
