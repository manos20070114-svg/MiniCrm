namespace MiniCrm.Application.Common
{
    public class PagedResult<P>
    {
        public int TotalCount { get; private set; }
        public IReadOnlyList<P> Items { get; private set; }

        public PagedResult(int totalCount, IReadOnlyList<P> items)
        {
            TotalCount = totalCount;
            Items = items;
            
        }


    }
}
