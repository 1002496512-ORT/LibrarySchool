using LibraryDTO;

namespace LibraryWS.LibraryORM
{
    public class CountryRepository : Repository, IRepository<Country>
    {
        public CountryRepository(DbContext dbContext, UOWCreators uowCreators)
            : base(dbContext, uowCreators)
        {
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM Countries WHERE CountryId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            return this.dbContext.Delete(sql) > 0;
        }

        public List<Country> GetAll()
        {
            List<Country> countries = new List<Country>();
            string sql = "SELECT * FROM Countries";
            this.dbContext.ClearParameters();
            using (var reader = this.dbContext.Read(sql))
            {
                while (reader.Read())
                {
                    countries.Add(this.uowCreators.CountryCreator.CreateModel(reader));
                }
            }
            return countries;
        }

        public Country GetById(string id)
        {
            string sql = "SELECT * FROM Countries WHERE CountryId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            using (var reader = this.dbContext.Read(sql))
            {
                if (reader.Read())
                {
                    return this.uowCreators.CountryCreator.CreateModel(reader);
                }
            }
            return null;
        }

        public bool Insert(Country model)
        {
            string sql = "INSERT INTO Countries (CountryName) VALUES (@CountryName)";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@CountryName", model.CountryName);
            return this.dbContext.Insert(sql) > 0;
        }

        public bool Update(Country model)
        {
            string sql = "UPDATE Countries SET CountryName = @CountryName WHERE CountryId = @CountryId";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@CountryName", model.CountryName);
            this.dbContext.AddParameter("@CountryId", model.CountryId);
            return this.dbContext.Update(sql) > 0;
        }
    }
}
