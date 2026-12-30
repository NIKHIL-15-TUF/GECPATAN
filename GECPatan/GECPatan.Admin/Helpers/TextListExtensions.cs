using Microsoft.EntityFrameworkCore;

namespace GECPatan.Admin.Helpers
{
    public static class TextListExtensions
    {
        /// <summary>
        /// Updates a child text list from newline-separated form input. Existing rows are
        /// reused (matched by position), so EF only writes, and audits, what really changed.
        /// </summary>
        public static void SyncTextList<T>(
            this DbSet<T> set,
            IEnumerable<T> existing,
            string? rawItems,
            Func<T, int> orderOf,
            Action<T, string, int> apply,
            Func<string, int, T> factory) where T : class
        {
            var items = (rawItems ?? "")
                .Split('\n')
                .Select(x => x.Trim())
                .Where(x => x.Length > 0)
                .ToList();

            var rows = existing.OrderBy(orderOf).ToList();

            for (int i = 0; i < items.Count; i++)
            {
                if (i < rows.Count)
                    apply(rows[i], items[i], i);
                else
                    set.Add(factory(items[i], i));
            }

            set.RemoveRange(rows.Skip(items.Count));
        }
    }
}
