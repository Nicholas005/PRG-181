using System.Collections.Generic;

class Program
{
    static void Colour()
    {//Command console Colour change
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Black;
        Console.Clear();
    }

    static void Main(string[] args)
    {
        Colour();
        List<Applicant> Applicants = new List<Applicant>();

        List<Applicant> QualifiedApplicants = new List<Applicant>();
        List<Applicant> UnqualifiedApplicants = new List<Applicant>();

        int DeniedApplicantCount = 0;

        bool applicationRetroSlice = true;
        while (applicationRetroSlice)
        {
            PerformLoadingEffect();
            Menu option = DisplayRetroSliceMenu();
            switch (option)
            {
                case Menu.CaptureDetails:
                    CaptureDetails(Applicants);
                    break;
                case Menu.CheckGameTokenQualification:
                    CheckGameTokenQualification(Applicants, QualifiedApplicants, UnqualifiedApplicants, ref DeniedApplicantCount);
                    ShowCurrentStats(QualifiedApplicants.Count, DeniedApplicantCount, QualifiedApplicants, UnqualifiedApplicants);
                    break;
                case Menu.ShowCurrentStats:
                    ShowAllScores(Applicants);
                    break;
                case Menu.CalculateAveragePizzas:
                    double averagePizzas = CalculateAveragePizzasPerFirstVisit(Applicants);
                    Console.WriteLine($"Average number of pizzas consumed per first visit: {averagePizzas:F2}");
                    break;
                case Menu.LowestAndHighest:
                    var (lowestAge, highestAge) = GetLowestAndHighestAge(Applicants);
                    Console.WriteLine($"Lowest Age: {lowestAge}, Highest Age: {highestAge}");
                    break;
                case Menu.CheckLongTermLoyalty:
                    CheckLongTermLoyaltyForIndividual(Applicants);
                    break;
                case Menu.ShowHighestScores:
                    ShowHighestScores(Applicants);
                    break;
                case Menu.Exit:
                    applicationRetroSlice = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    static Menu DisplayRetroSliceMenu()
    {
        Console.WriteLine("\n--- RetroSlice Menu ---");
        Console.WriteLine("1. Capture Applicants Details");
        Console.WriteLine("2. Check Applicants Game Token Qualification");
        Console.WriteLine("3. Show Applicants Current Stats");
        Console.WriteLine("4. Calculate Average Pizzas Per First Visit");
        Console.WriteLine("5. Show Lowest And Highest Ages Of Customers");
        Console.WriteLine("6. Check If Customers Qualify For Long-Term Loyalty Award");
        Console.WriteLine("7. Show Highest Scores");
        Console.WriteLine("8. Exit");
        Console.Write("Select an option: ");
        string choice = Console.ReadLine();
        return Enum.TryParse(choice, out Menu result) ? result : Menu.Invalid;
    }

    static void CaptureDetails(List<Applicant> applicants)
    {
        bool capturingApplicantsDetails = true;
        while (capturingApplicantsDetails)
        {
            Console.Write("Enter applicant's name: ");//Enter Applicants Name
            string applicantsName = Console.ReadLine();

            Console.Write("Enter applicant's age: ");//Enter Applicants Age
            int applicantsAge = int.Parse(Console.ReadLine());

            Console.Write("Enter applicant's high score rank: ");//Enter Applicants highscore rank
            int applicantsHighScoreRank = int.Parse(Console.ReadLine());

            Console.Write("Enter starting date as a loyal customer (yyyy-MM-dd): ");//Enter Applicants startdate of loyalty
            DateTime applicantsStartDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Enter number of pizzas consumed since first visit: ");//Enter Applicants total pizzas consumed
            int numberOfPizzasConsumed = int.Parse(Console.ReadLine());

            Console.Write("Enter applicant's bowling high score: ");//Enter Applicants bowling highscore
            int applicantsBowlingHighScore = int.Parse(Console.ReadLine());

            Console.Write("Is the applicant employed? (yes/no): ");//Enter Applicants employment status
            bool isApplicantEmployed = Console.ReadLine().ToLower() == "yes";

            SlushPuppyFlavor slushPuppyFlavor = SelectFavouritSlushPuppyFlavor();//Enter Applicants favourite Slush-puppy flavour

            Console.Write("Enter number of slush-puppies consumed since first visit: ");//Enter Applicants total consumed Slush-puppies
            int numberOfSlushPuppiesConsumed = int.Parse(Console.ReadLine());

            applicants.Add(new Applicant(applicantsName, applicantsAge, applicantsHighScoreRank, applicantsStartDate, numberOfPizzasConsumed, applicantsBowlingHighScore, isApplicantEmployed, slushPuppyFlavor, numberOfSlushPuppiesConsumed));

            Console.Write("Do you still want to capture any more applicants? (Y/N): ");//Enter if user wishes to add more applicants
            capturingApplicantsDetails = Console.ReadLine().ToLower() == "y";
        }
    }

    static SlushPuppyFlavor SelectFavouritSlushPuppyFlavor()
    {
        while (true)
        {
            Console.WriteLine("Select applicant's favourit slush-puppy flavor:");//Enter for users favourite slush puppy
            foreach (var flavor in Enum.GetValues(typeof(SlushPuppyFlavor)))
            {
                Console.WriteLine($"{(int)flavor}. {flavor}");
            }

            Console.Write("Enter applicants favourite slush-puppy flavor: ");
            if (int.TryParse(Console.ReadLine(), out int choice) && Enum.IsDefined(typeof(SlushPuppyFlavor), choice))
            {
                return (SlushPuppyFlavor)choice;
            }
            else
            {
                Console.WriteLine("Not a valid choice. Please try again.");
            }
        }
    }

    static void CheckGameTokenQualification(List<Applicant> Applicants, List<Applicant> QualifiedApplicants, List<Applicant> UnqualifiedApplicants, ref int DeniedApplicantCount)
    {
        QualifiedApplicants.Clear();
        UnqualifiedApplicants.Clear();
        DeniedApplicantCount = 0;

        foreach (var applicant in Applicants)
        {
            bool meetsBasicCriteria = applicant.ApplicantAge < 18 ||
                                      applicant.IsApplicantEmployed ||
                                      applicant.ApplicantsHighScoreRank > 2000 ||
                                      applicant.ApplicantsBowlingHighScore > 1500 ||
                                      (applicant.ApplicantsHighScoreRank + applicant.ApplicantsBowlingHighScore) / 2 > 1200 ||
                                      (applicant.NumberPizzasConsumed / ((DateTime.Now - applicant.ApplicantsStartDate).TotalDays / 30)) >= 3;

            bool disqualifyingConditions = (applicant.SlushPuppiesConsumed / ((DateTime.Now - applicant.ApplicantsStartDate).TotalDays / 30)) <= 4 ||
                                           applicant.FavouriteSlushPuppyFlavor != SlushPuppyFlavor.GooeyGulpGalore;

            bool qualifies = meetsBasicCriteria && !disqualifyingConditions;

            if (qualifies)
            {
                QualifiedApplicants.Add(applicant);
            }
            else
            {
                UnqualifiedApplicants.Add(applicant);
                DeniedApplicantCount++;
            }
        }

        Console.WriteLine("Qualification check completed.");
    }//Check if applicant qualifies for loyalty rewards

    static void ShowCurrentStats(int qualifiedCount, int deniedCount, List<Applicant> qualifiedApplicants, List<Applicant> unqualifiedApplicants)
    {//Stats of applicants
        Console.WriteLine("\n--- Current Stats ---");
        Console.WriteLine($"Qualified Applicants: {qualifiedCount}");
        Console.WriteLine($"Denied Applicants: {deniedCount}");

        Console.WriteLine("\n--- Detailed Table ---");
        Console.WriteLine($"{"Denied Applicants",-20} {"Qualified Applicants",20}");
        int maxCount = Math.Max(qualifiedApplicants.Count, unqualifiedApplicants.Count);

        for (int i = 0; i < maxCount; i++)
        {
            string deniedName = i < unqualifiedApplicants.Count ? unqualifiedApplicants[i].ApplicantName : string.Empty;
            string qualifiedName = i < qualifiedApplicants.Count ? qualifiedApplicants[i].ApplicantName : string.Empty;
            Console.WriteLine($"{deniedName,-20} {qualifiedName,20}");
        }
    }

    static void ShowAllScores(List<Applicant> applicants)
    {//All applicants stats
        Console.WriteLine("\n--- All Applicants' Scores ---");
        Console.WriteLine($"{"Name",-20} {"Arcade High Score",20} {"Bowling High Score",20}");
        foreach (var applicant in applicants)
        {
            Console.WriteLine($"{applicant.ApplicantName,-20} {applicant.ApplicantsHighScoreRank,20} {applicant.ApplicantsBowlingHighScore,20}");
        }
    }

    static double CalculateAveragePizzasPerFirstVisit(List<Applicant> applicants)
    {//average Pizzas consumed by persons
        double totalPizzas = applicants.Sum(a => a.NumberPizzasConsumed);
        return totalPizzas / applicants.Count;
    }

    static (int, int) GetLowestAndHighestAge(List<Applicant> applicants)
    {//Gets the highst and lowest people in age
        int lowestAge = int.MaxValue;
        int highestAge = int.MinValue;

        foreach (var applicant in applicants)
        {
            if (applicant.ApplicantAge < lowestAge)
                lowestAge = applicant.ApplicantAge;
            if (applicant.ApplicantAge > highestAge)
                highestAge = applicant.ApplicantAge;
        }

        return (lowestAge, highestAge);
    }

    static void CheckLongTermLoyaltyForIndividual(List<Applicant> applicants)
    {//redone Check of people who qualify for long term loyalty
        Console.Write("Enter the name of the applicant to check for long-term loyalty: ");
        string name = Console.ReadLine();
        Applicant applicant = applicants.FirstOrDefault(a => a.ApplicantName.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (applicant != null)
        {
            if ((DateTime.Now - applicant.ApplicantsStartDate).TotalDays >= 3650)
            {
                Console.WriteLine($"{applicant.ApplicantName} qualifies for the long-term loyalty award and receives unlimited credits.");
            }
            else
            {
                Console.WriteLine($"{applicant.ApplicantName} does not qualify for the long-term loyalty award.");
            }
        }
        else
        {
            Console.WriteLine($"Applicant named {name} not found.");
        }
    }

    static void PerformLoadingEffect()
    {//Simple loading effect
        Console.Write("Loading");
        for (int i = 0; i < 5; i++)
        {
            Thread.Sleep(500);
            Console.Write(".");
        }
        Console.WriteLine();
    }

    static void ShowHighestScores(List<Applicant> applicants)
    {//Shows who has the highest scores in what
        if (applicants.Count == 0)
        {
            Console.WriteLine("No applicants available to check scores.");
            return;
        }

        Applicant highestArcadeScoreApplicant = applicants.OrderByDescending(a => a.ApplicantsHighScoreRank).FirstOrDefault();
        Applicant highestBowlingScoreApplicant = applicants.OrderByDescending(a => a.ApplicantsBowlingHighScore).FirstOrDefault();

        if (highestArcadeScoreApplicant != null)
        {
            Console.WriteLine($"\nHighest Arcade Score: {highestArcadeScoreApplicant.ApplicantsHighScoreRank} by {highestArcadeScoreApplicant.ApplicantName}");
        }
        if (highestBowlingScoreApplicant != null)
        {
            Console.WriteLine($"Highest Bowling Score: {highestBowlingScoreApplicant.ApplicantsBowlingHighScore} by {highestBowlingScoreApplicant.ApplicantName}");
        }
    }

    enum Menu
    {
        Invalid = 0,
        CaptureDetails = 1,
        CheckGameTokenQualification = 2,
        ShowCurrentStats = 3,
        CalculateAveragePizzas = 4,
        LowestAndHighest = 5,
        CheckLongTermLoyalty = 6,
        ShowHighestScores = 7,
        Exit = 8
    }

    enum SlushPuppyFlavor
    {
        Grape = 1,
        Apple,
        Lime,
        GooeyGulpGalore,
        Berry,
        Cherry
    }

    class Applicant
    {
        public string ApplicantName { get; set; }
        public int ApplicantAge { get; set; }
        public int ApplicantsHighScoreRank { get; set; }
        public DateTime ApplicantsStartDate { get; set; }
        public int NumberPizzasConsumed { get; set; }
        public int ApplicantsBowlingHighScore { get; set; }
        public bool IsApplicantEmployed { get; set; }
        public SlushPuppyFlavor FavouriteSlushPuppyFlavor { get; set; }
        public int SlushPuppiesConsumed { get; set; }

        public Applicant(string name, int age, int highScoreRank, DateTime startDate, int pizzasConsumed, int bowlingHighScore, bool isEmployed, SlushPuppyFlavor slushPuppyFlavor, int slushPuppiesConsumed)
        {
            ApplicantName = name;
            ApplicantAge = age;
            ApplicantsHighScoreRank = highScoreRank;
            ApplicantsStartDate = startDate;
            NumberPizzasConsumed = pizzasConsumed;
            ApplicantsBowlingHighScore = bowlingHighScore;
            IsApplicantEmployed = isEmployed;
            FavouriteSlushPuppyFlavor = slushPuppyFlavor;
            SlushPuppiesConsumed = slushPuppiesConsumed;
        }
    }
}