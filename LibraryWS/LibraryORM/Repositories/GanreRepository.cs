using LibraryDTO;

namespace LibraryWS.LibraryORM
{
    public class GanreRepository : Repository, IRepository<Ganre>
    {
        public GanreRepository(DbContext dbContext, UOWCreators uowCreators)
            : base(dbContext, uowCreators)
        {
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM Ganres WHERE GanreId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            return this.dbContext.Delete(sql) > 0;
        }

        public List<Ganre> GetAll()
        {
            List<Ganre> ganres = new List<Ganre>();
            string sql = "SELECT * FROM Genres";
            this.dbContext.ClearParameters();
            using (var reader = this.dbContext.Read(sql))
            {
                while (reader.Read())
                {
                    ganres.Add(this.uowCreators.GanreCreator.CreateModel(reader));
                }
            }
            return ganres;
        }

        public Ganre GetById(string id)
        {
            string sql = "SELECT * FROM Ganres WHERE GanreId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            using (var reader = this.dbContext.Read(sql))
            {
                if (reader.Read())
                {
                    return this.uowCreators.GanreCreator.CreateModel(reader);
                }
            }
            return null;
        }

        public bool Insert(Ganre model)
        {
            string sql = "INSERT INTO Ganres (GanreName) VALUES (@GanreName)";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@GanreName", model.GanreName);
            return this.dbContext.Insert(sql) > 0;
        }

        public bool Update(Ganre model)
        {
            string sql = "UPDATE Ganres SET GanreName = @GanreName WHERE GanreId = @GanreId";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@GanreName", model.GanreName);
            this.dbContext.AddParameter("@GanreId", model.GanreId);
            return this.dbContext.Update(sql) > 0;
        }
    }
}
