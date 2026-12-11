using MyRow = MovieTutorial.MovieDB.GenreRow;

namespace MovieTutorial.MovieDB;

public interface IGenreRetrieveHandler : IRetrieveHandler<MyRow> { }

public class GenreRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandler<MyRow>(context), IGenreRetrieveHandler
{
}
