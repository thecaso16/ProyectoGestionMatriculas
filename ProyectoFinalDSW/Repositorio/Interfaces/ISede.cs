using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface ISede
    {
        IEnumerable<Sede> GetAllSede();
        Sede GetByIdSede(int id);
        string InsertSede(Sede sede);

        //Uncomment the following methods if you want to implement update and delete functionality
        //string UpdateSede(Sede sede);
        //string DeleteSede(int id);
    }
}
