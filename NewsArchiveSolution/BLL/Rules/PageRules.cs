namespace BLL
{
    public static class PageRules
    {
        public const int MaxPageSize = 50;
        public const int MaxPage = 1_000_000;

        public static int Page(int page) => Math.Clamp(page, 1, MaxPage);

        public static int Size(int pageSize) => Math.Clamp(pageSize, 1, MaxPageSize);

        public static int Last(int total, int pageSize) => Math.Max(1, (total + pageSize - 1) / pageSize);

        public static IEnumerable<int> Links(int page, int totalPages)
        {
            return Enumerable.Range(page - 3, 7).Append(1).Append(totalPages)
                .Where(p => p >= 1 && p <= totalPages)
                .Distinct()
                .Order();
        }
    }
}
