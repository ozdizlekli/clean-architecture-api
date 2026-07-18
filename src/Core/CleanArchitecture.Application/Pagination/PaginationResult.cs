namespace CleanArchitecture.Application.Features.CarFeatures.Queries.GetAllCar; // Eğitmenin kullandığı isim uzayını yazdım ki diğer dosyalar bulsun

public class PaginationResult<T>
{
    public IList<T> Items { get; set; } = new List<T>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
    public int TotalRecords { get; set; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}