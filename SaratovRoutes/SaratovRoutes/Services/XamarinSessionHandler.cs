using Supabase.Gotrue;
using Supabase.Gotrue.Interfaces;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Newtonsoft.Json;

namespace SaratovRoutes.Services
{
    public class XamarinSessionHandler : IGotrueSessionPersistence<Session>
    {
        private const string SessionKey = "supabase_session";

        public void SaveSession(Session session)
        {
            try
            {
                var json = JsonConvert.SerializeObject(session);
                Preferences.Set(SessionKey, json);
            }
            catch
            {
                // Обработка ошибки сохранения
            }
        }

        public Session LoadSession()
        {
            try
            {
                var json = Preferences.Get(SessionKey, null);
                if (string.IsNullOrEmpty(json))
                {
                    return null;
                }
                return JsonConvert.DeserializeObject<Session>(json);
            }
            catch
            {
                // Обработка ошибки загрузки
                return null;
            }
        }

        public void DestroySession()
        {
            try
            {
                Preferences.Remove(SessionKey);

            }
            catch
            {
                // Обработка ошибки удаления
            }
        }
    }
}
