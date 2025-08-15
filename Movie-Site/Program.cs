using Movie_Site.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Movie_Site.Models.DataContext>();


    if (!db.Movies.Any())
    {
        Console.WriteLine("Veritabanı boş, seed işlemi başlatılıyor...");

        db.Movies.AddRange(
            new Movie
            {
                Title = "Inception",
                Genre = "Science Fiction",
                Year = 2010,
                ImageUrl = "https://m.media-amazon.com/images/I/81p+xe8cbnL._AC_SY679_.jpg",
                Description = "Dom Cobb is a skilled thief who enters people’s dreams to steal secrets. He’s offered a chance to have his past crimes forgiven if he can successfully plant an idea into someone’s mind—an act called inception. Cobb and his team travel through layers of dreams, each more unstable than the last. Personal memories haunt Cobb, putting the mission at risk. The film explores reality, dreams, and the power of the subconscious."
            },
            new Movie
            {
                Title = "The Prestige",
                Genre = "Drama, Mystery, Sci-Fi",
                Year = 2006,
                ImageUrl = "https://m.media-amazon.com/images/I/41Jy9NN1UPL._AC_.jpg",
                Description = "Rival magicians Robert Angier and Alfred Borden compete for supremacy in Victorian-era London. Their obsession with outdoing each other leads to betrayal, sacrifice, and tragedy. Each magician guards his secrets while trying to uncover the other’s greatest illusion. The film blurs the line between magic and science. It’s a story of rivalry, obsession, and deception."
            },
            new Movie
            {
                Title = "The Matrix",
                Genre = "Action",
                Year = 1999,
                ImageUrl = "https://m.media-amazon.com/images/I/51EG732BV3L._AC_.jpg",
                Description = "Computer hacker Neo discovers that his reality is a simulation created by machines. Guided by Morpheus and Trinity, he joins a rebellion to free humanity. Neo learns to manipulate the Matrix and realizes he may be the One destined to save the world. The film is known for its groundbreaking action and philosophical questions. It explores reality, freedom, and the nature of existence."
            },
            new Movie
            {
                Title = "The Green Mile",
                Genre = "Drama, Fantasy",
                Year = 1999,
                ImageUrl = "https://img02.imgsinemalar.com/images/afis_dev/y/yesil-yol-1660915301.jpg",
                Description = "Paul Edgecomb works as a death row prison guard during the Great Depression. He meets John Coffey, a gentle giant with miraculous healing powers. Coffey’s innocence and kindness deeply affect the staff. The film follows their emotional journey, confronting themes of justice, compassion, and miracles. It’s a powerful story of humanity and redemption."
            },
            new Movie
            {
                Title = "Titanic",
                Genre = "Drama, Romance",
                Year = 1997,
                ImageUrl = "https://img04.imgsinemalar.com/images/afis_dev/t/titanik-1660915260.jpg",
                Description = "Rose and Jack, from different social backgrounds, fall in love aboard the RMS Titanic. Their romance unfolds as the ship embarks on its ill-fated maiden voyage. When the Titanic hits an iceberg, chaos and tragedy strike. Jack and Rose fight to survive as the ship sinks. The film blends epic romance with historical disaster."
            },
            new Movie
            {
                Title = "The Lord of the Rings: The Fellowship of the Ring",
                Genre = "Adventure, Drama, Fantasy",
                Year = 2001,
                ImageUrl = "https://img05.imgsinemalar.com/images/afis_dev/y/yuzuklerin-efendisi-kralin-donusu-1660915276.jpg",
                Description = "A young hobbit, Frodo, inherits a powerful ring that must be destroyed to save Middle-earth. He joins a fellowship of heroes—including Gandalf, Aragorn, and Legolas—to journey toward Mount Doom. The group faces dangers from orcs, dark forces, and betrayal. Friendship, courage, and sacrifice guide their quest. The film begins an epic fantasy adventure."
            },
            new Movie { Title = "Avatar", Genre = "Science Fiction", Year = 2009, ImageUrl = "https://m.media-amazon.com/images/I/61OUGpUfAyL._AC_SY679_.jpg", Description = "A paraplegic Marine named Jake Sully is sent to the alien world of Pandora. He infiltrates the Na'vi tribe by using a genetically engineered avatar. As he bonds with the natives, he falls in love with their way of life and Neytiri. Caught between his mission and his heart, Jake must choose sides when humans threaten Pandora. The film explores themes of identity, loyalty, and environmentalism." },
            new Movie { Title = "Gladiator", Genre = "Action, Drama", Year = 2000, ImageUrl = "https://www.mudiposter.com/upload/66d4e99660c646lq6HupwufK5ogPKLA4npKcIXuV-1.jpg", Description = "Roman general Maximus is betrayed and his family murdered by a corrupt prince. Forced into slavery, he rises through the ranks as a gladiator. Maximus seeks revenge against the new emperor, Commodus. His journey is one of loss, honor, and vengeance. The story is set against the backdrop of ancient Rome’s brutal arena." },
            new Movie { Title = "The Dark Knight", Genre = "Action, Crime, Drama", Year = 2008, ImageUrl = "https://upload.wikimedia.org/wikipedia/en/1/1c/The_Dark_Knight_%282008_film%29.jpg", Description = "Batman faces his toughest enemy, the Joker, who brings chaos to Gotham City. As crime rises, Batman must make difficult moral choices. The Joker pushes the city—and Batman—toward anarchy. Relationships are tested, including Bruce Wayne’s with Rachel and Harvey Dent. The film examines heroism, sacrifice, and the nature of justice." },
            new Movie { Title = "Forrest Gump", Genre = "Drama, Romance", Year = 1994, ImageUrl = "https://upload.wikimedia.org/wikipedia/tr/b/bb/Forrest_Gump_%28film%2C_1994%29.jpg", Description = "Forrest Gump, a man with a low IQ but a big heart, experiences pivotal moments in American history. Despite his limitations, he achieves great things in sports, war, and business. He deeply loves his childhood friend Jenny. Forrest’s innocence and optimism touch everyone he meets. The story highlights the power of kindness and perseverance." },
            new Movie { Title = "Schindler's List", Genre = "Biography, Drama, History", Year = 1993, ImageUrl = "https://m.media-amazon.com/images/I/81+H4lZVw+L._SL1500_.jpg", Description = "Oskar Schindler, a German businessman, saves over a thousand Jews during the Holocaust. He initially profits from the war but is moved by the suffering around him. Schindler risks his life and fortune to protect his Jewish workers. The film is a harrowing account of hope and humanity in dark times. Based on a true story, it is a tribute to courage and sacrifice." },
            new Movie { Title = "The Shawshank Redemption", Genre = "Drama", Year = 1994, ImageUrl = "https://upload.wikimedia.org/wikipedia/tr/e/e6/Esaretin-bedeli.jpg", Description = "Andy Dufresne is wrongly imprisoned for murder at Shawshank prison. He befriends Red and earns the trust of inmates and guards. Over decades, Andy maintains hope and dignity in harsh conditions. He ingeniously plans his escape. The story is about friendship, hope, and redemption." },
            new Movie { Title = "Pulp Fiction", Genre = "Crime, Drama", Year = 1994, ImageUrl = "https://tr.web.img3.acsta.net/c_310_420/img/b0/84/b084a546f12c2c371137ff7a7d6af6b9.jpg", Description = "Multiple stories about crime in Los Angeles are told in a nonlinear fashion. Hitmen Vincent and Jules navigate dangerous situations. A boxer, a gangster’s wife, and a briefcase all play key roles. The film is famous for its witty dialogue and shocking twists. It’s a landmark in modern cinema." },
            new Movie { Title = "Terminator 2: Judgment Day", Genre = "Action, Sci-Fi", Year = 1991, ImageUrl = "https://upload.wikimedia.org/wikipedia/tr/6/66/Terminator2_film_posteri.jpg", Description = "A young boy, John Connor, is targeted by a deadly new Terminator. A reprogrammed T-800 is sent to protect him. Together, they fight to prevent a future ruled by machines. Sarah Connor prepares her son for his destiny. The film features groundbreaking effects and intense action." },
            new Movie { Title = "Jurassic Park", Genre = "Adventure, Fantasy", Year = 1993, ImageUrl = "https://upload.wikimedia.org/wikipedia/tr/4/49/Jurassic_Park_film_posteri.jpg", Description = "Scientists clone dinosaurs to create a theme park. During a preview tour, security systems fail. Dinosaurs escape and threaten the guests’ lives. Chaos erupts as humans struggle to survive. The film is a thrilling adventure about science and nature gone awry." },
            new Movie { Title = "Up", Genre = "Comedy", Year = 2009, ImageUrl = "https://upload.wikimedia.org/wikipedia/en/0/05/Up_%282009_film%29.jpg", Description = "Elderly Carl Fredricksen fulfills his dream of adventure by flying his house to South America. He’s joined unexpectedly by a young boy, Russell. Together, they encounter talking dogs and rare birds. Their journey is full of humor and emotion. The story explores friendship, loss, and new beginnings." },
            new Movie { Title = "10 Things I Hate About You", Genre = "Romantic Comedy", Year = 1999, ImageUrl = "https://upload.wikimedia.org/wikipedia/tr/3/37/Senden_Nefret_Etmemin_10_Sebebi.jpg", Description = "In this modern high school retelling of Shakespeare’s play, two sisters have very different personalities. The strict father sets dating rules: Bianca can only date if her older sister Kat does. Patrick is paid to date Kat, but real feelings develop. Misunderstandings and schemes lead to heartfelt moments. The film blends romance and comedy." },
            new Movie { Title = "500 Days of Summer", Genre = "Romantic Comedy", Year = 2009, ImageUrl = "https://upload.wikimedia.org/wikipedia/en/d/d1/Five_hundred_days_of_summer.jpg", Description = "Tom falls in love with Summer, who doesn’t believe in true love. Their relationship is shown out of order, revealing ups and downs. Tom tries to understand what went wrong. He learns about expectations, reality, and moving on. The film is a fresh take on romantic relationships." },
            new Movie { Title = "I Am Legend", Genre = "Action, Sci-Fi", Year = 2007, ImageUrl = "https://m.media-amazon.com/images/S/pv-target-images/4c69b309228b4ec4e132fc8cbd5df14f770f26c577b9822488fc8bb65617d5fe.jpg", Description = "A virus wipes out most of humanity, leaving Dr. Robert Neville alone in New York. By day he searches for a cure; by night he hides from mutated creatures. His only companions are a dog and his memories. Neville clings to hope despite isolation. The story is about survival and the search for redemption." },
            new Movie { Title = "How to Lose a Guy in 10 Days", Genre = "Romantic Comedy", Year = 2003, ImageUrl = "https://tr.web.img2.acsta.net/c_310_420/pictures/bzp/03/29087.jpg", Description = "Andie, a journalist, tries to drive a man away in 10 days for an article. Ben, meanwhile, tries to make a woman fall for him to win a bet. They pick each other without knowing the other’s motives. Their antics lead to comical situations and real emotions. Romance develops despite their conflicting plans." },
            new Movie { Title = "Fight Club", Genre = "Action, Crime", Year = 1999, ImageUrl = "https://upload.wikimedia.org/wikipedia/tr/thumb/a/ab/D%C3%B6v%C3%BC%C5%9F_Kul%C3%BCb%C3%BC_film_afi%C5%9Fi.jpg/640px-D%C3%B6v%C3%BC%C5%9F_Kul%C3%BCb%C3%BC_film_afi%C5%9Fi.jpg", Description = "An insomniac office worker forms an underground fight club with the mysterious Tyler Durden. The club grows into an anarchist group. The narrator’s life spirals out of control. He questions reality, identity, and consumer culture. The film is a dark, thought-provoking commentary on modern life." }
            
        );
        db.SaveChanges();
    }
    
    Console.WriteLine("Film Sayısı (Database): " + db.Movies.Count());
}

app.Run();
