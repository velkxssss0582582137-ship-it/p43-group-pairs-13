static class Rotation
{
    // Условие: README.md, пункт 2.
    public static List<string> Rotate(List<string> names)
    {
        if (names.Count < 3)
        {
            return new List<string>(names);
        }

        List<string> rotated = new List<string>(names.Count);
        rotated.Add(names[0]);
        rotated.Add(names[names.Count - 1]);
        for (int i = 1; i < names.Count - 1; i++)
        {
            rotated.Add(names[i]);
        }
        return rotated;
    }
}
