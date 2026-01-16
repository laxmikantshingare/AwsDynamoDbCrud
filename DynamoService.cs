using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using AWSDynamoDBCrud.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AWSDynamoDBCrud.Services
{
    public class DynamoService
    {
        private readonly DynamoDBContext _context;

        public DynamoService()
        {
            var client = new AmazonDynamoDBClient(RegionEndpoint.USEast1);
            // Uses default AWS credentials
            //_context = new DynamoDBContext(client);
            //RegionEndpoint.USEast1
            //RegionEndpoint.EUCentral1
            //RegionEndpoint.APSouth1
            var config = new DynamoDBContextConfig
            {
                Conversion = DynamoDBEntryConversion.V2
               
            };
            _context = new DynamoDBContext(client, config);
        }



        // CREATE
        public async Task CreateUserAsync(DynamoUser user)
        {
            await _context.SaveAsync(user);
        }

        // READ
        public async Task<DynamoUser> GetUserAsync(string userId)
        {
            return await _context.LoadAsync<DynamoUser>(userId);
        }

        // UPDATE
        public async Task UpdateUserAsync(DynamoUser user)
        {
            await _context.SaveAsync(user);
        }

        // DELETE
        public async Task DeleteUserAsync(string userId)
        {
            await _context.DeleteAsync<DynamoUser>(userId);
        }
    }
}