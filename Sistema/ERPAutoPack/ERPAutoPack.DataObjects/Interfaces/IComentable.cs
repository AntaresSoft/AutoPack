using ERPAutoPack.DataObjects.ASEntities;
using System.Collections.Generic;

namespace ERPAutoPack.DataObjects.Interfaces
{
    public interface IComentable
    {
        int RefObjectID { get; }
        List<Comentario> Comentarios { get; }

        void ReadRefObjectByID(int id);
        void AgregarComentario(string comentario);
    }
}
