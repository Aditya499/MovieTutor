using MyRow = MovieTutorial.MovieDB.GenreRow;

namespace MovieTutorial.MovieDB;

public interface IGenreDeleteHandler : IDeleteHandler<MyRow> { }

public class GenreDeleteHandler(IRequestContext context)
    : DeleteRequestHandler<MyRow>(context), IGenreDeleteHandler
{
}
