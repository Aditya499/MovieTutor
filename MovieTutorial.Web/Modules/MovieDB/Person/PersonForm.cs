namespace MovieTutorial.MovieDB.Forms;

[FormScript("MovieDB.Person")]
[BasedOnRow(typeof(PersonRow), CheckNames = true)]
public class PersonForm
{
    [Tab("Person")]
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime? BirthDate { get; set; }
    public string BirthPlace { get; set; }
    public Gender? Gender { get; set; }
    public int? Height { get; set; }
    public string PrimaryImage { get; set; }
    public string GalleryImages { get; set; }

    [Tab("Movies"), SkipNameCheck, PersonMovieGrid, LabelWidth("0")]
    public string MoviesGrid { get; set; }
}
