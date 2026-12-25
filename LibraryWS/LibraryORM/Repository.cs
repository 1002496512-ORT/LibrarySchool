using LibraryWS.LibraryORM.ModelCreators;

namespace LibraryWS.LibraryORM
{
    public class Repository
    {
       protected DbContext dbContext;
       protected UOWCreators uowCreators;

        public Repository(DbContext dbContext,
                          UOWCreators uowCreators)
        {
            this.dbContext = dbContext;
            this.uowCreators = uowCreators;
        }
    }
}
