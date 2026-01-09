namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IList<string> result = FizzBuzz(15);

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }   
        }

        public static IList<string> FizzBuzz(int n)
        { 
        IList<string> retList = new List<string>();

            for (int i = 1; i <= n; i++)
            {
                string temp = string.Empty;

                if (i % 3 == 0)
                {
                    temp += "Fizz";
                }

                if (i % 5 == 0)
                {
                    temp += "Buzz";
                }

                if (string.IsNullOrWhiteSpace(temp))
                {
                    temp += i;
                }

                retList.Add(temp);
            }

            return retList;
        }
    }
}
