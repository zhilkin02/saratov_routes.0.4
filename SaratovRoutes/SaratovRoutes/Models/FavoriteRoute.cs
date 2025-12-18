using Postgrest.Models;
using Supabase.Gotrue;
using System;

namespace SaratovRoutes.Models
{
    [Postgrest.Attributes.Table("favorite_routes")]
    public class FavoriteRoute : BaseModel
    {
        [Postgrest.Attributes.PrimaryKey("id")]
        public long Id { get; set; }

        [Postgrest.Attributes.Column("user_id")]
        public string UserId { get; set; }

        [Postgrest.Attributes.Column("route_id")]
        public long RouteId { get; set; }

        // Это свойство не является колонкой в таблице, но может использоваться 
        // для загрузки связанных данных о маршруте.
        [Postgrest.Attributes.Reference(typeof(Route))]
        public Route Route { get; set; }
    }
}
