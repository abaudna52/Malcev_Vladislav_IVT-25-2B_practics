using System.Collections;
using PeopleLibrary.Models;

namespace PeopleLibrary.Comparers;

public class PersonAgeComparer : IComparer
{
    public int Compare(object x, object y)
    {
        if (x is not Person first || y is not Person second)
        {
            throw new ArgumentException("Оба объекта должны иметь тип Person.");
        }

        return first.Age.CompareTo(second.Age);
    }
}
