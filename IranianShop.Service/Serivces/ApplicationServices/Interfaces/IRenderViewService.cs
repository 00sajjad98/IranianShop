using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Interfaces
{
    public interface IRenderViewService
    {
        Task<string> RenderToStringAsync(string viewName, object model);
    }
}
