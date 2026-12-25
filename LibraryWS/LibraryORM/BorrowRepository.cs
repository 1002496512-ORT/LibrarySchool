using LibraryDTO;

namespace LibraryWS.LibraryORM
{
    public class BorrowRepository : Repository, IRepository<Borrow>
    {
        public BorrowRepository(DbContext dbContext, UOWCreators uowCreators)
            : base(dbContext, uowCreators)
        {
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM Borrows WHERE BorrowId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            return this.dbContext.Delete(sql) > 0;
        }

        public List<Borrow> GetAll()
        {
            List<Borrow> borrows = new List<Borrow>();
            string sql = "SELECT * FROM Borrows";
            this.dbContext.ClearParameters();
            using (var reader = this.dbContext.Read(sql))
            {
                while (reader.Read())
                {
                    borrows.Add(this.uowCreators.BorrowCreator.CreateModel(reader));
                }
            }
            return borrows;
        }

        public Borrow GetById(string id)
        {
            string sql = "SELECT * FROM Borrows WHERE BorrowId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            using (var reader = this.dbContext.Read(sql))
            {
                if (reader.Read())
                {
                    return this.uowCreators.BorrowCreator.CreateModel(reader);
                }
            }
            return null;
        }

        public bool Insert(Borrow model)
        {
            string sql = @"INSERT INTO Borrows (ReaderId, BookId, BorrowDate, BorrowStatus)
                          VALUES (@ReaderId, @BookId, @BorrowDate, @BorrowStatus)";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@ReaderId", model.ReaderId);
            this.dbContext.AddParameter("@BookId", model.BookId);
            this.dbContext.AddParameter("@BorrowDate", model.BorrowDate);
            this.dbContext.AddParameter("@BorrowStatus", model.BorrowStatus);
            return this.dbContext.Insert(sql) > 0;
        }

        public bool Update(Borrow model)
        {
            string sql = @"UPDATE Borrows SET
                           ReaderId = @ReaderId,
                           BookId = @BookId,
                           BorrowDate = @BorrowDate,
                           BorrowStatus = @BorrowStatus
                           WHERE BorrowId = @BorrowId";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@ReaderId", model.ReaderId);
            this.dbContext.AddParameter("@BookId", model.BookId);
            this.dbContext.AddParameter("@BorrowDate", model.BorrowDate);
            this.dbContext.AddParameter("@BorrowStatus", model.BorrowStatus);
            this.dbContext.AddParameter("@BorrowId", model.BorrowId);
            return this.dbContext.Update(sql) > 0;
        }
    }
}
