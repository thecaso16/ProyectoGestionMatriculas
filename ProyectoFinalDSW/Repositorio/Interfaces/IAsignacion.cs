using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface IAsignacion
    {
        IEnumerable<Asignacion> GetAllAsignacion();
        Asignacion GetByIdAsignacion(string id);
        string InsertAsignacion(Asignacion asignacion);
        string UpdateAsignacion(Asignacion asignacion);
        string DeleteAsignacion(string id);
    }
}
