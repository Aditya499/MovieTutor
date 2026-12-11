using MyRow = MovieTutorial.MovieDB.MovieCastRow;

namespace MovieTutorial.MovieDB;

public interface IMovieCastListHandler : IListHandler<MyRow> { }

public class MovieCastListHandler(IRequestContext context)
    : ListRequestHandler<MyRow>(context), IMovieCastListHandler
{
}
