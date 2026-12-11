using MyRow = MovieTutorial.MovieDB.MovieCastRow;

namespace MovieTutorial.MovieDB;

public interface IMovieCastRetrieveHandler : IRetrieveHandler<MyRow> { }

public class MovieCastRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandler<MyRow>(context), IMovieCastRetrieveHandler
{
}
