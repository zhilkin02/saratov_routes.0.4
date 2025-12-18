using Postgrest.Attributes;
using Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SaratovRoutes.Models
{
    [Table("routes")] // Это имя таблицы, которую мы создали в Supabase
    public class Route: BaseModel
    {
        /*    public int Id { get; set; }
            public string time { get; set; }
            public string Title { get; set; }
            public string Type { get; set; }
            public string City { get; set; }
            public string ImgRoutes { get; set; }
            public string ImgRoute { get; set; }
            public string Description { get; set; }
            public string Coordinates { get; set; }

            */
        [PrimaryKey("id", false)]
        public long Id { get; set; }

        [Column("user_id")]
        public string UserId { get; set; }

        [Column("title")]
        public string Title { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("city")]
        public string City { get; set; }

        [Column("time")]
        public string Time { get; set; }

        [Column("coordinates")]
        public string Coordinates { get; set; }

       /* [Column("status")]
        public string Status { get; set; }*/

        [Column("type")]
        public string Type { get; set; }

        [Column("image_url")]
        public string ImageUrl { get; set; }

        [Column("images_gallery")]
        public string[] ImagesGallery { get; set; }

    }
}
