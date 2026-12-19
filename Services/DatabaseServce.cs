using AuraStay_MobilApp.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.Marshalling.IIUnknownCacheStrategy;

namespace AuraStay_MobilApp.Services
{
    public class DatabaseService //amacı : sqllite bağlan, kullanıcı ekle, login yap, kullancı kontrolü
    {
        private SQLiteAsyncConnection _db;

        private const string DbFileName = "AuraStayDb.db";
        //filne name yol olarak yazılmamalı çünkü uygulama telefona vs kurulduğunda masaüstü orda olmuycak, paketlenmiş olarak arar böyle olursa
        //
        // Bağlantıyı hazırla: gömülü dosyayı yazılabilir klasöre kopyala, sonra bağlan
        private async Task InitAsync()
        {
            if (_db is not null)
                return;

            string targetPath = @"C:\Users\ceren\OneDrive\Desktop\AuraStayDb.db";

            System.Diagnostics.Debug.WriteLine("AÇILAN DB: " + targetPath);
            System.Diagnostics.Debug.WriteLine("DOSYA VAR MI: " + System.IO.File.Exists(targetPath));

            _db = new SQLiteAsyncConnection(targetPath);

            // Gerçekte hangi veritabanı dosyası açılmış?
            var databaseInfo = await _db.QueryAsync<DatabaseInfo>(
                "PRAGMA database_list;");

            foreach (var db in databaseInfo)
            {
                System.Diagnostics.Debug.WriteLine("DB DOSYASI: " + db.File);
            }

            // Açılan veritabanında hangi tablolar var?
            var tables = await _db.QueryAsync<TableInfo>(
                "SELECT name FROM sqlite_master WHERE type='table';");

            foreach (var table in tables)
            {
                System.Diagnostics.Debug.WriteLine("TABLO: " + table.Name);
            }
        }

        // Yeni kullanıcı ekle (ham INSERT query'si)
        public async Task<int> AddUserAsync(User user)
        {
            await InitAsync();

            return await _db.ExecuteAsync( //dışardan gelecekleri ekledik
                @"INSERT INTO User (FirstName, LastName, Email, Phone, Password, MarketingOptIn, CreatedAt)
              VALUES (?, ?, ?, ?, ?, ?, ?);",
                user.FirstName, user.LastName, user.Email, user.Phone,
                user.Password, user.MarketingOptIn, user.CreatedAt);
        }

        // E-posta zaten kayıtlı mı?
        public async Task<bool> EmailExistsAsync(string email)
        {
            await InitAsync();

            int count = await _db.ExecuteScalarAsync<int>(
                "SELECT COUNT(*) FROM User WHERE Email = ?;", email);

            return count > 0;
        }

        // Login için: e-posta + şifre ile kullanıcı bul
        public async Task<User> GetUserAsync(string email, string password)
        {
            await InitAsync();

            var results = await _db.QueryAsync<User>(
                "SELECT * FROM User WHERE Email = ? AND Password = ? LIMIT 1;",
                email, password);

            return results.FirstOrDefault();
        }

        // Tüm kategorileri getirmek için 
        public async Task<List<Category>> GetCategoriesAsync()
        {
            await InitAsync(); //consturctor gibi çalışıcak, veritabanı adresini geiricek

            return await _db.QueryAsync<Category>("SELECT * FROM Category ORDER BY Id;");//auto mapper gibi mapleniyor burda
        }
        public async Task<List<City>> GetCitiesAsync()
        {
            await InitAsync();

            return await _db.QueryAsync<City>("SELECT * FROM City ORDER BY Name;");
        }


        public async Task<List<Campaign>> GetCampaignsAsync()
        {
            //Slider verilerini ana sayfaya getir
            await InitAsync();
            return await _db.QueryAsync<Campaign>("SELECT * FROM Campaign ORDER BY Id;");
        }
        public async Task<List<Trip>> GetTripsAsync(string travelDate)
        { //belirli seferelri getiricek tarihe göre , fiyata göre de sıralıcak
            await InitAsync();

            return await _db.QueryAsync<Trip>(
                "SELECT * FROM Trip WHERE TravelDate = ? ORDER BY Price;",
                travelDate);
        }
        /// Tüm seferleri getir (test için)
        public async Task<List<Trip>> GetAllTripsAsync()
        {
            await InitAsync();
            return await _db.QueryAsync<Trip>("SELECT * FROM Trip ORDER BY Price;");
        }

        public async Task<List<Trip>> GetAllTripsWithAmenitiesAsync()
        {
            await InitAsync();

            // 1) Seferleri çek (fiyata göre sıralı)
            var trips = await _db.QueryAsync<Trip>("SELECT * FROM Trip ORDER BY Price;");

            if (trips.Count == 0)
                return trips;

            // 2) TÜM sefer-olanak eşleşmelerini tek sorguda çek (JOIN)
            var rows = await _db.QueryAsync<TripAmenityRow>(
                @"SELECT ta.TripId AS TripId, a.Name AS Name, a.IconCode AS IconCode
              FROM TripAmenity ta
              JOIN Amenity a ON a.Id = ta.AmenityId;");

            // 3) Eşleşmeleri seferlere dağıt
            foreach (var trip in trips)
            {
                trip.AmenityList = rows
                    .Where(r => r.TripId == trip.Id)
                    .Select(r => new Amenity { Name = r.Name, IconCode = r.IconCode })
                    .ToList();
            }

            // 4) En ucuz sefere işaret koy
            trips[0].IsCheapest = true;

            return trips;
        }

        public async Task<List<Seat>> GetSeatsAsync(int tripId)
        {
            await InitAsync();

            return await _db.QueryAsync<Seat>(
                "SELECT * FROM Seat WHERE TripId = ? ORDER BY Number;",
                tripId);
        }

        // Tek bir seferi Id ile getir
        public async Task<Trip> GetTripByIdAsync(int tripId)
        {
            await InitAsync();

            var results = await _db.QueryAsync<Trip>(
                "SELECT * FROM Trip WHERE Id = ? LIMIT 1;", tripId);

            return results.FirstOrDefault();
        }

    }
    public class DatabaseInfo
    {
        public int Seq { get; set; }
        public string Name { get; set; }
        public string File { get; set; }
    }

    public class TableInfo
    {
        public string Name { get; set; }
    }

}
