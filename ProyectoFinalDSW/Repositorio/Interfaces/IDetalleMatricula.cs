using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface IDetalleMatricula
    {
        IEnumerable<DetalleMatricula> GetAllDet();
        DetalleMatricula GetByIdDet(string id);
        string InsertDet(DetalleMatricula detalleMatricula);
        string UpdateDet(DetalleMatricula detalleMatricula);
        string DeleteDet(string id);
    }
}
