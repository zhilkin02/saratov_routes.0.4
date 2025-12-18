using System;
using System.Collections.Generic;
using System.Text;
using Postgrest.Attributes;
using SQLite;

namespace SaratovRoutes.Models
{
   public class Story
    {
        [SQLite.PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public byte[] ImageData { get; set; }
        public DateTime CreatedDate { get; set; }
        public string ImagePath { get; set; }
        public string Coordinates { get; set; }
        public string City { get; set; }
    }
}
