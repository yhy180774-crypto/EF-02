using EF_02.Configurations;

namespace EF_02
{

            using Microsoft.EntityFrameworkCore;

class Program
        {
            static void Main(string[] args)
            {
                using (var context = new EventHubContext())
                {
                    context.Database.EnsureCreated();

                    if (context.Database.CanConnect())
                    {
                        Console.WriteLine("Database Created Successfully!");

                        Console.WriteLine("Organizers: " +
                            context.Organizers.Count());

                        Console.WriteLine("Organizer Profiles: " +
                            context.OrganizerProfiles.Count());

                        Console.WriteLine("Events: " +
                            context.Events.Count());

                        Console.WriteLine("Attendees: " +
                            context.Attendees.Count());

                        Console.WriteLine("Badges: " +
                            context.Badges.Count());
                    }
                    else
                    {
                        Console.WriteLine("Database Connection Failed!");
                    }
                }

                Console.ReadKey();
            }
        }

    }
    

