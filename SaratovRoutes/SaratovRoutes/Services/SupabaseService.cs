using Supabase;
using System;
using System.Collections.Generic;
using System.Text;
using Supabase.Gotrue.Interfaces;

namespace SaratovRoutes.Services
{
    internal class SupabaseService
    {
        private const string SupabaseUrl = "https://qlbpkwxrmgsaqfksicsn.supabase.co";
        private const string SupabasePublicKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6InFsYnBrd3hybWdzYXFma3NpY3NuIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NjQ1MTk0MzcsImV4cCI6MjA4MDA5NTQzN30.ncydM1_NkhLYq_8JVvguan2kfYtv3Ei06lvCaaNuORM";

        private static Client _instance;

        public static Client Instance
        {
            get
            {
                if (_instance == null)
                {
                    var options = new SupabaseOptions
                    {
                        AutoConnectRealtime = true,
                        SessionHandler = new XamarinSessionHandler()

                    };
                    _instance = new Client(SupabaseUrl, SupabasePublicKey, options);
                }
                return _instance;
            }
        }

    }
}
