namespace PhotoGUI.Helpers
{
    using System.Collections.Generic;
    public static class EnumerableExtensions
    {
        public static int IndexOf<T>(this IEnumerable<T> source, T value)
        {
            int index = 0;
            var comparer = EqualityComparer<T>.Default; // or pass in as a parameter
            foreach (T item in source)
            {
                if (comparer.Equals(item, value)) return index;
                index++;
            }
            return -1;
        }

        //public static int IndexOf<T>(this IEnumerable<T> obj, T value, IEqualityComparer<T> comparer)
        //{
        //    comparer = comparer ?? EqualityComparer<T>.Default;
        //    var found = obj
        //        .Select((a, i) => new { a, i })
        //        .FirstOrDefault(x => comparer.Equals(x.a, value));
        //    return found == null ? -1 : found.i;
        //}
    }
}