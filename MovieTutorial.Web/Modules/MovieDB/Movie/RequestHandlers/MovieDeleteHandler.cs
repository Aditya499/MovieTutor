using MyRow = MovieTutorial.MovieDB.MovieRow;

namespace MovieTutorial.MovieDB;

public interface IMovieDeleteHandler : IDeleteHandler<MyRow> { }

public class MovieDeleteHandler(IRequestContext context)
    : DeleteRequestHandler<MyRow>(context), IMovieDeleteHandler
{
}
