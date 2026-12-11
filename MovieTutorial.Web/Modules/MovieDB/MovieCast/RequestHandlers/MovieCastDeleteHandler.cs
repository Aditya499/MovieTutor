using MyRow = MovieTutorial.MovieDB.MovieCastRow;

namespace MovieTutorial.MovieDB;

public interface IMovieCastDeleteHandler : IDeleteHandler<MyRow> { }

public class MovieCastDeleteHandler(IRequestContext context)
    : DeleteRequestHandler<MyRow>(context), IMovieCastDeleteHandler
{
}
