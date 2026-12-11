using MyRow = MovieTutorial.MovieDB.PersonRow;

namespace MovieTutorial.MovieDB;

public interface IPersonSaveHandler : ISaveHandler<MyRow> { }

public class PersonSaveHandler(IRequestContext context)
    : SaveRequestHandler<MyRow>(context), IPersonSaveHandler
{
}
