using WeatherApp.API.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Microsoft.Extensions.Configuration; 

namespace WeatherApp.API.Services
{
    public class UsersService
    {
 
        private readonly IMongoCollection<User> _usersCollection;

        public UsersService(IConfiguration configuration)
        {
          
            var connectionString = configuration.GetSection("MongoDb:ConnectionString").Value;
            var databaseName = configuration.GetSection("MongoDb:DatabaseName").Value;


            var mongoClient = new MongoClient(connectionString);
            var mongoDatabase = mongoClient.GetDatabase(databaseName);

            _usersCollection = mongoDatabase.GetCollection<User>("Users");
        }

     

        public async Task<List<User>> GetAsync() =>
            await _usersCollection.Find(_ => true).ToListAsync();


        public async Task<User?> GetAsync(string id) =>
            await _usersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        public async Task<User?> GetByUsernameAsync(string username) =>
            await _usersCollection.Find(x => x.Username == username).FirstOrDefaultAsync();


        public async Task CreateAsync(User newUser) =>
            await _usersCollection.InsertOneAsync(newUser);


        public async Task UpdateAsync(string id, User updatedUser) =>
            await _usersCollection.ReplaceOneAsync(x => x.Id == id, updatedUser);

        public async Task RemoveAsync(string id) =>
            await _usersCollection.DeleteOneAsync(x => x.Id == id);
    }
}