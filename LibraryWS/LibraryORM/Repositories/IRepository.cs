namespace LibraryWS.LibraryORM
{
    public interface IRepository<T>
    {
        bool Insert (T model);

        bool Update(T model);
        
        bool Delete(string id);

        List<T> GetAll();

        T GetById(string id);

        
    }
}
