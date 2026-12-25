using GraphQL.DataAccess.Entity;

namespace GraphQL.DataAccess.Data
{
    public static class DataSeeder
    {
        public static void SeedData(AppDbContext db)
        {
            if (db.Hall.Any() || db.Movie.Any()) return;

            var halls = new[]
            {
                new Hall { Name = "Большой зал", Rows = 6, SeatsPerRow = 10 },
                new Hall { Name = "Малый зал", Rows = 4, SeatsPerRow = 8 }
            };
            var movies = new[]
            {
                new Movie { Title = "Берег маяка", Duration = 105 },
                new Movie { Title = "Маршрут 17", Duration = 95 },
                new Movie { Title = "Время прилива", Duration = 115 },
                new Movie { Title = "Письма из июня", Duration = 88 }
            };
            db.Movie.AddRange(movies);
            db.Hall.AddRange(halls);
            var today = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified);
            for (int day = -7; day <= 14; day++)
            {
                for (int i = 0; i < 6; i++)
                {
                    var screening = new Screening
                    {
                        Movie = movies[(i + day + 8) % movies.Length],
                        Hall = halls[i % 2],
                        StartsAt = today.AddDays(day).AddHours(10 + 2 * i),
                        Price = 250 + 50 * i
                    };
                    int count = i == 0 ? 12 : (day + 8) * (i + 3) % (screening.Hall.Capacity + 1);
                    for (int j = 0; j < count; j++)
                    {
                        int place = (j * 7 + i) % screening.Hall.Capacity;
                        screening.Tickets.Add(new Ticket
                        {
                            Row = place / screening.Hall.SeatsPerRow + 1,
                            Number = place % screening.Hall.SeatsPerRow + 1
                        });
                    }
                    db.Screening.Add(screening);
                }
            }
            db.SaveChanges();
        }
    }
}
