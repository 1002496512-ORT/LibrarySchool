using LibraryDTO;

namespace LibraryWS.LibraryORM
{
    public class ReaderRepository : Repository, IRepository<Reader>
    {
        public ReaderRepository(DbContext dbContext, UOWCreators uowCreators)
            : base(dbContext, uowCreators)
        {
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM Readers WHERE ReaderId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            return this.dbContext.Delete(sql) > 0;
        }

        public List<Reader> GetAll()
        {
            List<Reader> readers = new List<Reader>();
            string sql = "SELECT * FROM Readers";
            this.dbContext.ClearParameters();
            using (var reader = this.dbContext.Read(sql))
            {
                while (reader.Read())
                {
                    readers.Add(this.uowCreators.ReaderCreator.CreateModel(reader));
                }
            }
            return readers;
        }

        public Reader GetById(string id)
        {
            string sql = "SELECT * FROM Readers WHERE ReaderId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            using (var reader = this.dbContext.Read(sql))
            {
                if (reader.Read())
                {
                    return this.uowCreators.ReaderCreator.CreateModel(reader);
                }
            }
            return null;
        }

        public bool Insert(Reader model)
        {
            string sql = @"INSERT INTO Readers (ReaderId, ReaderFirstName, ReaderLastName, ReaderAdress,
                          ReaderTelephone, ReaderImage, CityId, ReaderNickName, ReaderPassword, ReaderSalt)
                          VALUES (@ReaderId, @ReaderFirstName, @ReaderLastName, @ReaderAdress,
                          @ReaderTelephone, @ReaderImage, @CityId, @ReaderNickName, @ReaderPassword, @ReaderSalt)";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@ReaderId", model.ReaderId);
            this.dbContext.AddParameter("@ReaderFirstName", model.ReaderFirstName);
            this.dbContext.AddParameter("@ReaderLastName", model.ReaderLastName);
            this.dbContext.AddParameter("@ReaderAdress", model.ReaderAdress);
            this.dbContext.AddParameter("@ReaderTelephone", model.ReaderTelephone);
            this.dbContext.AddParameter("@ReaderImage", model.ReaderImage);
            this.dbContext.AddParameter("@CityId", model.CityId);
            this.dbContext.AddParameter("@ReaderNickName", model.ReaderNickName);
            this.dbContext.AddParameter("@ReaderPassword", model.ReaderPassword);
            this.dbContext.AddParameter("@ReaderSalt", model.ReaderSalt);
            return this.dbContext.Insert(sql) > 0;
        }

        public bool Update(Reader model)
        {
            string sql = @"UPDATE Readers SET
                           ReaderFirstName = @ReaderFirstName,
                           ReaderLastName = @ReaderLastName,
                           ReaderAdress = @ReaderAdress,
                           ReaderTelephone = @ReaderTelephone,
                           ReaderImage = @ReaderImage,
                           CityId = @CityId,
                           ReaderNickName = @ReaderNickName,
                           ReaderPassword = @ReaderPassword,
                           ReaderSalt = @ReaderSalt
                           WHERE ReaderId = @ReaderId";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@ReaderFirstName", model.ReaderFirstName);
            this.dbContext.AddParameter("@ReaderLastName", model.ReaderLastName);
            this.dbContext.AddParameter("@ReaderAdress", model.ReaderAdress);
            this.dbContext.AddParameter("@ReaderTelephone", model.ReaderTelephone);
            this.dbContext.AddParameter("@ReaderImage", model.ReaderImage);
            this.dbContext.AddParameter("@CityId", model.CityId);
            this.dbContext.AddParameter("@ReaderNickName", model.ReaderNickName);
            this.dbContext.AddParameter("@ReaderPassword", model.ReaderPassword);
            this.dbContext.AddParameter("@ReaderSalt", model.ReaderSalt);
            this.dbContext.AddParameter("@ReaderId", model.ReaderId);
            return this.dbContext.Update(sql) > 0;
        }
    }
}
