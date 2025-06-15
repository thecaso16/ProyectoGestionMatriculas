using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface IAula
    {
        IEnumerable<Aula> GetAllAula();
        Aula GetByIdAula(string id);
        string InsertAula(Aula aula);
        string UpdateAula(Aula aula);
        string DeleteAula(string id);
    }
}
