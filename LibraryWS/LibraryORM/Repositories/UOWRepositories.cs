namespace LibraryWS.LibraryORM
{
    public class UOWRepositories
    {
        AuthorRepository authorRepository;
        BorrowRepository borrowRepository;
        CityRepository cityRepository;
        CountryRepository countryRepository;
        GanreRepository genreRepository;
        ReaderRepository readerRepository;

         BookRepository bookRepository;
        DbContext dbContext;
        UOWCreators uowCreators;

        public UOWRepositories(DbContext dbContext, UOWCreators uowCreators)
        {
            this.dbContext = dbContext;
            this.uowCreators = uowCreators;
        }   

        public AuthorRepository AuthorRepository
        {
            get
            {
                if (authorRepository == null)
                {
                    authorRepository = new AuthorRepository(this.dbContext, this.uowCreators);
                }
                return authorRepository;
            }
        }

        public BorrowRepository BorrowRepository
        {
            get
            {
                if (borrowRepository == null)
                {
                    borrowRepository = new BorrowRepository(this.dbContext, this.uowCreators);
                }
                return borrowRepository;
            }
        }

        public CityRepository CityRepository
        {
            get
            {
                if (cityRepository == null)
                {
                    cityRepository = new CityRepository(this.dbContext, this.uowCreators);
                }
                return cityRepository;
            }
        }
        public CountryRepository CountryRepository
        {
            get
            {
                if (countryRepository == null)
                {
                    countryRepository = new CountryRepository(this.dbContext, this.uowCreators);
                }
                return countryRepository;
            }
        }
        public GanreRepository GenreRepository
        {
            get
            {
                if (genreRepository == null)
                {
                    genreRepository = new GanreRepository(this.dbContext, this.uowCreators);
                }
                return genreRepository;
            }
        }
        public ReaderRepository ReaderRepository
        {
            get
            {
                if (readerRepository == null)
                {
                    readerRepository = new ReaderRepository(this.dbContext, this.uowCreators);
                }
                return readerRepository;
            }
        }

        public BookRepository BookRepository
        {
            get
            {
                if (bookRepository == null)
                {
                    bookRepository = new BookRepository(this.dbContext, this.uowCreators);
                }
                return bookRepository;
            }
        }
    }
}
