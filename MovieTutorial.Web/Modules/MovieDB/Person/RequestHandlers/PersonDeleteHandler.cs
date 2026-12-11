using MyRow = MovieTutorial.MovieDB.PersonRow;

namespace MovieTutorial.MovieDB;

public interface IPersonDeleteHandler : IDeleteHandler<MyRow> { }

public class PersonDeleteHandler(IRequestContext context)
    : DeleteRequestHandler<MyRow>(context), IPersonDeleteHandler
{
}
