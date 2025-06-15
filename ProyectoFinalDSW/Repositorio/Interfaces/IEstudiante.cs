using ProyectoFinalDSW.Models;
namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface IEstudiante
    {
        IEnumerable<Estudiante> GetAllEstudiante();
        Estudiante GetByIdEstudiante(string id);
        string InsertEstudiante(Estudiante estudiante);
        string UpdateEstudiante(Estudiante estudiante);
        string DeleteEstudiante(string id);
    }
}
