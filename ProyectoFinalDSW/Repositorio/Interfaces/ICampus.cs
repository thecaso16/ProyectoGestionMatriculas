using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface ICampus
    {
        IEnumerable<Campus> GetAllCampus();
        Campus GetByIdCampus(string id);
        string InsertCampus(Campus campus);
        string UpdateCampus(Campus campus);
        string DeleteCampus(string id);
    }
}
