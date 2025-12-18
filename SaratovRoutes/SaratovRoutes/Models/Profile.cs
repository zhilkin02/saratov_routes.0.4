using Postgrest.Attributes;
using Postgrest.Models;
using System;

namespace SaratovRoutes.Models
{
    [Table("profiles")]
    public class Profile : BaseModel
    {
        [PrimaryKey("id")]
        public Guid Id { get; set; }

        [Column("is_admin")]
        public bool IsAdmin { get; set; }
    }
}
