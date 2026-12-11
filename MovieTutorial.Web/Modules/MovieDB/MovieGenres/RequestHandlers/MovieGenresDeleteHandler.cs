using MyRow = MovieTutorial.MovieDB.MovieGenresRow;

namespace MovieTutorial.MovieDB;

public interface IMovieGenresDeleteHandler : IDeleteHandler<MyRow> { }

public class MovieGenresDeleteHandler(IRequestContext context)
    : DeleteRequestHandler<MyRow>(context), IMovieGenresDeleteHandler
{
}
