using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface ICiclo
    {
        IEnumerable<Ciclo> GetAllCiclo();
        Ciclo GetByIdCiclo(int id);
        string InsertCiclo(Ciclo ciclo);
        string UpdateCiclo(Ciclo ciclo);
        string DeleteCiclo(int id);
    }
}
