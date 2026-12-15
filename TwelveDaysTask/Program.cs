namespace TwelveDaysTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] gifts = { "partridge in a pear tree", "turtle doves", "French hens", "calling birds", "gold rings", "geese a-laying", "swans a-swimming", "maids a-milking", "ladies dancing", "lords a-leaping", "pipers piping", "drummers drumming" };
            int day = 3;
            Console.WriteLine($"On the {day}rd day of Christmas my true love sent to me {day} {gifts[day-1]}");



        }
    }
}
