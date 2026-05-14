using ProyectoKiosco2026.BD.Datos;

namespace ProyectoKiosco2026.Repositorio.Repositorios
{
    public interface IRepositorio<E> where E : class, IEntityBase
    {
        Task<bool> Existe(int id);
        Task<int> Insert(E entity);
        Task<List<E>> Select();
        Task<E?> SelectById(int id);
        Task<bool> Update(int id, E entity);
        Task<bool> UpdatePrecio(int id, decimal nuevoPrecio);
    }
}