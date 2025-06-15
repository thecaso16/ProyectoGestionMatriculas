using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface IProfesor
    {
        IEnumerable<Profesor> GetAllProfesor();
        Profesor GetByIdProfesor(string id);
        string InsertProfesor(Profesor profesor);
        string UpdateProfesor(Profesor profesor);
        string DeleteProfesor(string id);
    }
}
