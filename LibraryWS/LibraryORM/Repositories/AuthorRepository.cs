using LibraryDTO;
namespace LibraryWS.LibraryORM
{
    public class AuthorRepository : Repository, IRepository<Author>
    {
        public AuthorRepository(DbContext dbContext,
                                UOWCreators uowCreators) :
               base(dbContext, uowCreators)
        {
        }
    
        public bool Delete(string id)
        {
            string sql = "DELETE FROM Authors WHERE AuthorId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            return this.dbContext.Delete(sql) > 0;
        }

        public List<Author> GetAll()
        {
            List<Author> authors = new List<Author>();
            string sql = "SELECT * FROM Authors";
            this.dbContext.ClearParameters();
            using (var reader = this.dbContext.Read(sql))
            {
                while (reader.Read())
                {
                    authors.Add(
                        this.uowCreators.AuthorCreator.CreateModel(reader)
                    );
                }
            }
            return authors;
        }

        public Author GetById(string id)
        {
          
            string sql = "SELECT * FROM Authors WHERE AuthorId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            using (var reader = this.dbContext.Read(sql))
            {
                if (reader.Read())
                {
                    return this.uowCreators.AuthorCreator.CreateModel(reader);
                   
                }
            }
            return null;
        }

        public bool Insert(Author model)
        {
            string sql = $@"INSERT INTO Authors (AuthorFirstName,
                            AuthorLastName, AuthorPicture, AuthorYear, 
                            CountryId)
                            VALUES (@AuthorFirstName, @AuthorLastName,
                                    @AuthorPicture, @AuthorYear,
                                    @CountryId)";

            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@AuthorFirstName", model.AuthorFirstName);
            this.dbContext.AddParameter("@AuthorLastName", model.AuthorLastName);
            this.dbContext.AddParameter("@AuthorPicture", model.AuthorPicture);
            this.dbContext.AddParameter("@AuthorYear", model.AuthorYear);
            this.dbContext.AddParameter("@CountryId", model.CountryId);

            return this.dbContext.Insert(sql) > 0;
        }

        public bool Update(Author model)
        {
            string sql = $@"UPDATE Authors SET 
                            AuthorFirstName = @AuthorFirstName,
                            AuthorLastName = @AuthorLastName, 
                            AuthorPicture = @AuthorPicture, 
                            AuthorYear = @AuthorYear, 
                            CountryId = @CountryId
                            WHERE AuthorId = @AuthorId";

            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@AuthorFirstName", model.AuthorFirstName);
            this.dbContext.AddParameter("@AuthorLastName", model.AuthorLastName);
            this.dbContext.AddParameter("@AuthorPicture", model.AuthorPicture);
            this.dbContext.AddParameter("@AuthorYear", model.AuthorYear);
            this.dbContext.AddParameter("@CountryId", model.CountryId);
            this.dbContext.AddParameter("@AuthorId", model.AuthorId);

            return this.dbContext.Update(sql) > 0;
        }
    }
}
