using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Newtonsoft.Json;

namespace IranianShop.Service.Serivces.ApplicationServices.Implementation
{
    public class AlertService : IAlertService
    {
        public object ShowAlert(AlertType alertType, AlertActionType alertActionType, string title, string text)
        {
            object alertContent = new
            {
                title = title,
                text = text,
                AlertActionType = alertActionType.ToString(),
                AlertType = alertType.ToString()
            };

            return JsonConvert.SerializeObject(alertContent);
        }
    }
}
