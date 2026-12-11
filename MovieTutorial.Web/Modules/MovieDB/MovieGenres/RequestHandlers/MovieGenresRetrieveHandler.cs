using MyRow = MovieTutorial.MovieDB.MovieGenresRow;

namespace MovieTutorial.MovieDB;

public interface IMovieGenresRetrieveHandler : IRetrieveHandler<MyRow> { }

public class MovieGenresRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandler<MyRow>(context), IMovieGenresRetrieveHandler
{
}
