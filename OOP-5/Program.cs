namespace OOP_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1

            //Q1
            //an interface is a contract that a class must follow, it enables polymorphism and allows multiple inheritance (behavior only) and removes tight coupling between classes

            //Q2
            //A- the Greet method in the Translator class now implements the two interfaces, if we call Translator.Greet() we don't know which Greet method will be called

            //B- explicit implementation

            //C- no we need a reference from the interface to call the method ,
            //Translator translator = new Translator();
            //((IEnglishSpeaker)translator).Greet();
            //or IEnglishSpeaker englishSpeaker = translator; 
            //englishSpeaker.Greet();

            //Q3
            // a shallow copy copies only the first level of the object, while a deep copy copies all levels of the object,
            // i would use a shallow copy when the object is simple , and a deep copy when the object is complex and contains references to other objects
            // if you change the copied object in a shallow copy, it will affect the original object

            //Q4
            // Dev - IT
            // QA - Testing 
            // e1 did not change because strings are immutable

            #endregion

            #region Part 2
            Cinema cinema = new Cinema("Route");
            cinema.OpenCinema();
            StandardTicket t1 = new StandardTicket("Movie A", 100, "A1");
            VIPTicket t2 = new VIPTicket("Movie B", 150, true);
            IMAXTicket t3 = new IMAXTicket("Movie C", 200, true);
            t1.BookTicket();
            t2.BookTicket();
            t3.BookTicket();
            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);
            cinema.print();
            VIPTicket t4 = (VIPTicket)t2.Clone();
            t4.MovieName = "Movie D";
            Console.WriteLine("====== Printing After Change ======");
            t2.print();
            t4.print();
            t1.CancelBooking();
            Console.WriteLine("====== t1 after Cancelling ======");
            t1.print();
            Console.WriteLine("====== Printing From Booking Helper ======");
            Iprintable[] arr =  { t1, t2, t3, t4 };
            BookingHelper.print(arr);
            cinema.CloseCinema();
            #endregion
        }
    }
}
