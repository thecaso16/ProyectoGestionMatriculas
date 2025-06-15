using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface ICarrera
    {
        IEnumerable<Carrera> GetAllCarr();
        Carrera GetByIdCarr(string id);
        string InsertCarr(Carrera carrera);
        string UpdateCarr(Carrera carrera);
        string DeleteCarr(string id);
    }
}
