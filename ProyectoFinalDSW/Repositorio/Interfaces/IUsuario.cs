using ProyectoFinalDSW.Models;

namespace ProyectoFinalDSW.Repositorio.Interfaces
{
    public interface IUsuario
    {
        Usuario ValidarUsuario(string usuario, string contrasena);

        IEnumerable<Usuario> GetAllUsuario();
        Usuario GetByIdUsuario(string id);
        string InsertUsuario(Usuario usuario);
        string UpdateUsuario(Usuario usuario);
        string DeleteUsuario(string id);
    }

}
