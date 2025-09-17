namespace ChallengeLabs_11._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "loonbalxballpoon";
            Console.Write(CountOccurrences(text));
        }
        static int CountOccurrences(string text)
        { 
            int count = 0;
            int index = 0;
            char [] chars = text.ToLower().ToCharArray();
            Dictionary<char, int> charCount = new Dictionary<char, int>();
            foreach (char c in chars)
            {
                if (charCount.ContainsKey(c))
                {
                    charCount[c]++;
                }
                else
                {
                    charCount[c] = 1;
                }
            }
            int bCount = charCount.ContainsKey('b') ? charCount['b']/1 : 0;
            int aCount = charCount.ContainsKey('a') ? charCount['a'] /1 : 0;
            int lCount = charCount.ContainsKey('l') ? charCount['l']/2 : 0;
            int oCount = charCount.ContainsKey('o') ? charCount['o'] / 2 : 0;
            int nCount = charCount.ContainsKey('n') ? charCount['n'] / 1 : 0;
            count = Math.Min(bCount, Math.Min(aCount, Math.Min(lCount, Math.Min(oCount, nCount))));
            return count;
            //balloon, b= 1, a=1, l=2, o=2, n=1

        }
    }
}
