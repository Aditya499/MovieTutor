using FluentMigrator;

namespace MovieTutorial.Migrations.DefaultDB;

[DefaultDB, MigrationKey(20221114_1703)]
public class DefaultDB_20221114_1703_MovieData : AutoReversingMigration
{
    public override void Up()
    {
        Insert.IntoTable("Movie")
            .Row(new
            {
                Title = "The Matrix",
                Description = "A computer hacker learns from mysterious rebels about the true nature of his reality and his role in the war against its controllers.",
                Storyline = "Thomas A. Anderson is a man living two lives. By day he is an average computer programmer and by night a hacker known as Neo. Neo has always questioned his reality, but the truth is far beyond his imagination.",
                Year = 1999,
                ReleaseDate = new DateTime(1999, 3, 31),
                Runtime = 136
            })
            .Row(new
            {
                Title = "The Lord of the Rings: The Fellowship of the Ring",
                Description = "A meek Hobbit from the Shire and eight companions set out on a journey to destroy the powerful One Ring and save Middle-earth from the Dark Lord Sauron.",
                Storyline = "An ancient Ring thought lost for centuries has been found, and through a strange twist in fate has been given to a small Hobbit named Frodo. When Gandalf discovers the Ring is in fact the One Ring of the Dark Lord Sauron, Frodo must make an epic quest to the Cracks of Doom in order to destroy it.",
                Year = 2001,
                ReleaseDate = new DateTime(2001, 12, 19),
                Runtime = 178
            })
            .Row(new
            {
                Title = "Fight Club",
                Description = "An insomniac office worker and a devil-may-care soap maker form an underground fight club that evolves into much more.",
                Storyline = "A ticking-time-bomb insomniac and a slippery soap salesman channel primal male aggression into a shocking new form of therapy.",
                Year = 1999,
                ReleaseDate = new DateTime(1999, 10, 15),
                Runtime = 139
            })
            .Row(new
            {
                Title = "The Godfather",
                Description = "The aging patriarch of an organized crime dynasty transfers control of his clandestine empire to his reluctant youngest son.",
                Storyline = "Don Vito Corleone, head of a mafia family, decides to hand over his empire to his youngest son Michael. However, his decision unintentionally puts the lives of his loved ones in grave danger.",
                Year = 1972,
                ReleaseDate = new DateTime(1972, 3, 24),
                Runtime = 175
            })
            .Row(new
            {
                Title = "The Good, the Bad and the Ugly",
                Description = "A bounty hunting scam joins two men in an uneasy alliance against a third in a race to find a fortune in gold buried in a remote cemetery.",
                Storyline = "Blondie, The Good, is a professional gunslinger who is out trying to earn a few dollars. Angel Eyes, The Bad, is a hit man who always commits to a task and sees it through, as long as he is paid to do so. And Tuco, The Ugly, is a wanted outlaw trying to take care of his own hide.",
                Year = 1966,
                ReleaseDate = new DateTime(1967, 12, 29),
                Runtime = 161
            });
    }
}
