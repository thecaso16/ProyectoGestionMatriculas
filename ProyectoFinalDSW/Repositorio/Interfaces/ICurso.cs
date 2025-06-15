using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface ICurso
    {
        IEnumerable<Curso> GetAllCurso();
        Curso GetByIdCurso(string id);
        string InsertCurso(Curso curso);
        string UpdateCurso(Curso curso);
        string DeleteCurso(string id);   
    }
}
