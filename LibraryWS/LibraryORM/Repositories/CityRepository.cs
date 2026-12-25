using LibraryDTO;

namespace LibraryWS.LibraryORM
{
    public class CityRepository : Repository, IRepository<City>
    {
        public CityRepository(DbContext dbContext, UOWCreators uowCreators)
            : base(dbContext, uowCreators)
        {
        }

        public bool Delete(string id)
        {
            string sql = "DELETE FROM Cities WHERE CityId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            return this.dbContext.Delete(sql) > 0;
        }

        public List<City> GetAll()
        {
            List<City> cities = new List<City>();
            string sql = "SELECT * FROM Cities";
            this.dbContext.ClearParameters();
            using (var reader = this.dbContext.Read(sql))
            {
                while (reader.Read())
                {
                    cities.Add(this.uowCreators.CityCreator.CreateModel(reader));
                }
            }
            return cities;
        }

        public City GetById(string id)
        {
            string sql = "SELECT * FROM Cities WHERE CityId = @Id";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@Id", id);
            using (var reader = this.dbContext.Read(sql))
            {
                if (reader.Read())
                {
                    return this.uowCreators.CityCreator.CreateModel(reader);
                }
            }
            return null;
        }

        public bool Insert(City model)
        {
            string sql = "INSERT INTO Cities (CityName) VALUES (@CityName)";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@CityName", model.CityName);
            return this.dbContext.Insert(sql) > 0;
        }

        public bool Update(City model)
        {
            string sql = "UPDATE Cities SET CityName = @CityName WHERE CityId = @CityId";
            this.dbContext.ClearParameters();
            this.dbContext.AddParameter("@CityName", model.CityName);
            this.dbContext.AddParameter("@CityId", model.CityId);
            return this.dbContext.Update(sql) > 0;
        }
    }
}
