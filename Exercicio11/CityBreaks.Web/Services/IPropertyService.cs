namespace CityBreaks.Web.Services;
public interface IPropertyService
{
    Task<bool> DeleteAsync(int id);
}