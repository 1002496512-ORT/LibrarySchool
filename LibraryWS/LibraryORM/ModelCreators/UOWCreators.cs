namespace LibraryWS.LibraryORM
{
    public class UOWCreators
    {
        AuthorCreator authorCreator;
        BookCreator bookCreator;
        BorrowCreator borrowCreator;
        CityCreator cityCreator;
        CountryCreator countryCreator;
        GanreCreator ganreCreator;
        ReaderCreator readerCreator;

       public AuthorCreator AuthorCreator
        {
            get
            {
                if (authorCreator == null)
                    authorCreator = new AuthorCreator();
                return authorCreator;
            }
        }
        public BookCreator BookCreator
        {
            get
            {
                if (bookCreator == null)
                    bookCreator = new BookCreator();
                return bookCreator;
            }
        }
        public BorrowCreator BorrowCreator
        {
            get
            {
                if (borrowCreator == null)
                    borrowCreator = new BorrowCreator();
                return borrowCreator;
            }
        }
        public CityCreator CityCreator
        {
            get
            {
                if (cityCreator == null)
                    cityCreator = new CityCreator();
                return cityCreator;
            }
        }
        public CountryCreator CountryCreator
        {
            get
            {
                if (countryCreator == null)
                    countryCreator = new CountryCreator();
                return countryCreator;
            }
        }
        public GanreCreator GanreCreator
        {
            get
            {
                if (ganreCreator == null)
                    ganreCreator = new GanreCreator();
                return ganreCreator;
            }
        }
        public ReaderCreator ReaderCreator
        {
            get
            {
                if (readerCreator == null)
                    readerCreator = new ReaderCreator();
                return readerCreator;
            }
        }




    }
}
