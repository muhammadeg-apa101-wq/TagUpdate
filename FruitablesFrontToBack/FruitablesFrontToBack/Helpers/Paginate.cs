namespace FruitablesFrontToBack.Helpers
{
    public class Paginate<T>
    {
        public IEnumerable<T> Datas { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPage { get; set; }

        public Paginate(IEnumerable<T> datas, int page, int totalPage)
        {
            Datas = datas;
            CurrentPage = page;
            TotalPage = totalPage;
        }

        public bool HasPrevious => CurrentPage > 1;

        public bool HasNext => CurrentPage < TotalPage;
    }
}
