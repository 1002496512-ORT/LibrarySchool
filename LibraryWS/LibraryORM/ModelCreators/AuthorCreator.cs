using LibraryDTO;
using System.Data;
namespace LibraryWS.LibraryORM
{
    public class AuthorCreator : IModelCreator<Author>
    {
        public Author CreateModel(IDataReader reader)
        {

            Author author = new Author();
            author.AuthorId = Convert.ToString(reader["AuthorId"]);
            author.AuthorFirstName = Convert.ToString(reader["AuthorFirstName"]);
            author.AuthorLastName = Convert.ToString(reader["AuthorLastName"]);
            author.AuthorPicture = Convert.ToString(reader["AuthorPicture"]);
            author.AuthorYear = Convert.ToInt16(reader["AuthorYear"]);
            author.CountryId = Convert.ToInt16(reader["CountryId"]);
            return author;
        }
    }
}
