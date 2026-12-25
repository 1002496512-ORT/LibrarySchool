using LibraryDTO;
namespace LibraryWS.LibraryORM
{
    public class BookRepository : Repository, IRepository<Book>
    {
        public BookRepository(DbContext dbContext,
                                UOWCreators uowCreators) :
               base(dbContext, uowCreators)
        {
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM Books WHERE BookId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            return this.dbContext.Delete(sql) > 0;
        }

        public List<Book> GetAll()
        {
            List<Book> books = new List<Book>();
            string sql = "SELECT * FROM Books";
            this.dbContext.ClearParameters();
            using (var reader = this.dbContext.Read(sql))
            {
                while (reader.Read())
                {
                    books.Add(
                        this.uowCreators.BookCreator.CreateModel(reader)
                    );
                }
            }
            return books;
        }

        public Book GetById(string id)
        {

            string sql = "SELECT * FROM Books WHERE BookId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            using (var reader = this.dbContext.Read(sql))
            {
                if (reader.Read())
                {
                    return this.uowCreators.BookCreator.CreateModel(reader);

                }
            }
            return null;
        }

        public bool Insert(Book model)
        {
            string sql = @"INSERT INTO Books (BookId, BookName, BookImage,
                            BookDescription)
                            VALUES (@BookId, @BookName, @BookImage,
                                    @BookDescription)";

            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@BookId", model.BookId);
            this.dbContext.AddParameter("@BookName", model.BookName);
            this.dbContext.AddParameter("@BookDescription", model.BookDescription);
            this.dbContext.AddParameter("@BookImage", model.BookImage);

            return this.dbContext.Insert(sql) > 0;
        }

        public bool Update(Book model)
        {
            string sql = @"UPDATE Books SET
                            BookName = @BookName,
                            BookDescription = @BookDescription,
                            BookImage = @BookImage
                            WHERE BookId = @BookId";

            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@BookName", model.BookName);
            this.dbContext.AddParameter("@BookDescription", model.BookDescription);
            this.dbContext.AddParameter("@BookImage", model.BookImage);
            this.dbContext.AddParameter("@BookId", model.BookId);

            return this.dbContext.Update(sql) > 0;
        }
    }
}
