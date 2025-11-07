namespace MvcVoertuig.Data
{
    public static class SeedData
    {

        public static void EnsureCreated(WebApplication app)
        {
            try
            {
                using (var scope = app.Services.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    if (!context.Voertuigen.Any())
                    {
                        foreach (var car in DefaultData.VoerTuigen)
                        {
                            context.Voertuigen.Add(car);
                        }
                        context.SaveChanges();
                    }
                }
            }

            catch
            {
                throw new Exception("Er is iets misgegaan bij het inladen van de data");
            }
        }
    }
}
