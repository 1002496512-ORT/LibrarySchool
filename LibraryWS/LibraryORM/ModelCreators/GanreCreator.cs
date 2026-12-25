using LibraryDTO;
using System.Data;

namespace LibraryWS.LibraryORM
{
    public class GanreCreator : IModelCreator<Ganre>
    {
        public Ganre CreateModel(IDataReader reader)
        {
            return new Ganre()
            {
                 GanreId = Convert.ToString(reader["GenreId"]),
                 GanreName = Convert.ToString(reader["GenreName"])
            };
        }
    }
}
