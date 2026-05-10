namespace Html_hazi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Class1> list = Class2.FileReader("index2.html");
            foreach (Class1 item in list)
            {
                Console.WriteLine(item);
            }

            var tagCounts = list.GroupBy(tagName => tagName.tag)
                                .Select(group => new { Tag = group.Key, Count = group.Count() });
            foreach (var tagCount in tagCounts)
            {
                Console.WriteLine($"{tagCount.Tag}: {tagCount.Count}");
            }
            var longestContentTag = list.OrderByDescending(c => c.content.Length).First();
            Console.WriteLine($"longest content: {longestContentTag.tag} length: {longestContentTag.content.Length}");
        }
    }
}
