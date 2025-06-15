using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface IMatricula
    {
        IEnumerable<Matricula> GetAllMatri();
        Matricula GetByIdMatri(string id);
        string InsertMatri(Matricula matricula);
        string UpdateMatri(Matricula matricula);
        string DeleteMatri(string id);
    }
}
