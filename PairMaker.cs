static class PairMaker
{
    // Условие: README.md, пункт 1.
    public static List<Pair> MakePairs(List<string> names)
    {
        List<Pair> pairs = new List<Pair>();
        int half = names.Count / 2;
        for (int i = 0; i < half; i++)
        {
            pairs.Add(new Pair(names[i], names[names.Count - 1 - i]));
        }
        return pairs;
    }
}
