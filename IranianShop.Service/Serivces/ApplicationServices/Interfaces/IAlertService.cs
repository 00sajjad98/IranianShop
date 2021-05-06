using IranianShop.Service.Enums.Alert;

namespace IranianShop.Service.Serivces.ApplicationServices.Interfaces
{
    public interface IAlertService
    {
        object ShowAlert(AlertType alertType, AlertActionType alertActionType, string title, string text);
    }
}
