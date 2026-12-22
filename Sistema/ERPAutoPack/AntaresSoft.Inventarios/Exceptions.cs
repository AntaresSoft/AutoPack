using System;

namespace AntaresSoft.Inventarios
{
    [Serializable]
    public class ASInventarioNoToStockException : ASSafeMessageException
    {
        public ASInventarioNoToStockException() { }
        public ASInventarioNoToStockException(string message) : base(message) { }
        public ASInventarioNoToStockException(string message, Exception inner) : base(message, inner) { }
        protected ASInventarioNoToStockException(
          System.Runtime.Serialization.SerializationInfo info,
          System.Runtime.Serialization.StreamingContext context)
            : base(info, context) { }
    }
}
