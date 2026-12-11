using MyRow = MovieTutorial.MovieDB.MovieRow;

namespace MovieTutorial.MovieDB;

public interface IMovieRetrieveHandler : IRetrieveHandler<MyRow> { }

public class MovieRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandler<MyRow>(context), IMovieRetrieveHandler
{
}
