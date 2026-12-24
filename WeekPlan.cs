static class WeekPlan
{
    // Условие: README.md, пункт 3.
    public static List<Pair> AllPairs(List<string> names, int days)
    {
        List<Pair> allPairs = new List<Pair>();
        List<string> current = new List<string>(names);
        for (int day = 0; day < days; day++)
        {
            if (day > 0)
            {
                current = Rotation.Rotate(current);
            }
            allPairs.AddRange(PairMaker.MakePairs(current));
        }
        return allPairs;
    }

    // Условие: README.md, пункт 4.
    public static bool HasRepeats(List<Pair> pairs)
    {
        for (int i = 0; i < pairs.Count; i++)
        {
            for (int j = i + 1; j < pairs.Count; j++)
            {
                bool sameOrder = pairs[i].First == pairs[j].First && pairs[i].Second == pairs[j].Second;
                bool reversedOrder = pairs[i].First == pairs[j].Second && pairs[i].Second == pairs[j].First;
                if (sameOrder || reversedOrder)
                {
                    return true;
                }
            }
        }
        return false;
    }
}
