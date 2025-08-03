using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using NZWalks.API.Repositories;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using System.Text.Json.Serialization;

namespace NZWalks.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WalkDifficultiesController : Controller
    {
        private readonly IWalkDifficultyRepository walkDifficultyRepository;
        private readonly IMapper mapper;
        IConnection connection;
        ConnectionFactory factory = new ConnectionFactory()
        {
            HostName = "localhost",
            VirtualHost = "/",
            Port = 5672,
            UserName ="guest",
            Password = "guest",
        };
        public WalkDifficultiesController(IWalkDifficultyRepository walkDifficultyRepository, IMapper mapper)
        {
            this.walkDifficultyRepository = walkDifficultyRepository;
            this.mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "reader")]
        public async Task<IActionResult> GetAllWalkDifficulties()
        {
            var walkDifficultiesDomain = await walkDifficultyRepository.GetAllAsync();

            // Convert Domain to DTOs
            var walkDifficultiesDTO = mapper.Map<List<Models.DTO.WalkDifficulty>>(walkDifficultiesDomain);

            return Ok(walkDifficultiesDTO);
        }

        [HttpGet]
        [Route("{id:guid}")]
        [ActionName("GetWalkDifficultyById")]
        [Authorize(Roles = "reader")]
        public async Task<IActionResult> GetWalkDifficultyById(Guid id)
        {
            var walkDifficulty = await walkDifficultyRepository.GetAsync(id);
            if (walkDifficulty == null)
            {
                return NotFound();
            }

            // Convert Domain to DTOs
            var walkDifficultyDTO = mapper.Map<Models.DTO.WalkDifficulty>(walkDifficulty);

            return Ok(walkDifficultyDTO);
        }

        [HttpPost]
        //[Authorize(Roles = "writer")]
        public async Task<IActionResult> AddWalkDifficultyAsync(
            Models.DTO.AddWalkDifficultyRequest addWalkDifficultyRequest)
        {
            // validate incoming request
            //if (!ValidateAddWalkDifficultyAsync(addWalkDifficultyRequest))
            //{
            //    return BadRequest(ModelState);
            //}

            // Convert DTO to Domain model

            var walkDifficultyDomain = new Models.Domain.WalkDifficulty
            {
                Code = addWalkDifficultyRequest.Code
            };

            // Call repository add DB
            //walkDifficultyDomain = await walkDifficultyRepository.AddAsync(walkDifficultyDomain);

            // using rabbitMQ
            using (connection = await factory.CreateConnectionAsync())
            using (var channel = await connection.CreateChannelAsync())
            {
                await channel.ExchangeDeclareAsync("ex.fanout", "fanout", true, false, null);
                await channel.QueueDeclareAsync("walkDifficulty.queue1", true, false, false, null);
                await channel.QueueBindAsync("walkDifficulty.queue1", "ex.fanout", "", null);
                string message = JsonConvert.SerializeObject(walkDifficultyDomain);
                await channel.BasicPublishAsync("ex.fanout", "",false, Encoding.UTF8.GetBytes(message));
            }
            

            // xử lý message trên Rabbit
            //var consumer =  new EventingBasicConsumer(channel);
            //consumer.Received += async (Molde, e) =>
            //{
            //    var body = e.Body.ToArray();
            //    var message = JsonConvert.DeserializeObject(Encoding.UTF8.GetString(body));
            //    await Task.Delay(500);
            //    var walkDifficultyDomaina = mapper.Map<Models.Domain.WalkDifficulty>(message);
            //    await walkDifficultyRepository.AddAsync(walkDifficultyDomaina);
            //    channel.BasicConsume("walkDifficulty.queue1", false, consumer);
            //};
            // Convert Domain to DTO
            var walkDifficultyDTO = mapper.Map<Models.DTO.WalkDifficulty>(walkDifficultyDomain);

            // Return response
            return CreatedAtAction(nameof(GetWalkDifficultyById), 
                new { id = walkDifficultyDTO.Id }, walkDifficultyDTO);
        }

        [HttpPut]
        public async Task<IActionResult> RegisDatabaseAsync()
        {
            var walkDifficultiesDomain = await walkDifficultyRepository.GetAllAsync();
            using (connection = await factory.CreateConnectionAsync())
            using (var channel = await connection.CreateChannelAsync())
            {
                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += async (Model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var data = JsonConvert.DeserializeObject(Encoding.UTF8.GetString(body));
                    await Task.Delay(1000);
                    var walkDifficultyDomaina = mapper.Map<Models.Domain.WalkDifficulty>(data);
                    walkDifficultyDomaina = await walkDifficultyRepository.AddAsync(walkDifficultyDomaina);
                    if (string.IsNullOrEmpty(walkDifficultyDomaina.Code))
                    {
                        await channel.BasicNackAsync(ea.DeliveryTag,false,true);
                    }
                    await channel.BasicAckAsync(ea.DeliveryTag, false);
                    
                };
                var consumertag = await channel.BasicConsumeAsync("walkDifficulty.queue1", false, consumer);
                

            }
            //connection = factory.CreateConnection();
            //var channel = connection.CreateModel();
            //var consumer = new EventingBasicConsumer(channel);
            //consumer.Received += Consumer_Recieved;

            var walkDifficultiesDTO = mapper.Map<List<Models.DTO.WalkDifficulty>>(walkDifficultiesDomain);
            return Ok(walkDifficultiesDTO);
        }
        private static async Task ProcessMessageAsync(string message)
        {
            // Mô phỏng thời gian xử lý tin nhắn
            await Task.Delay(1000);  // Giả lập xử lý bất đồng bộ
            Console.WriteLine($"Processed message: {message}");
        }
        //private async void pullDataIntoDB(string exchange, string queue, IChannel channe)
        //{
        //    var consumer = new AsyncEventingBasicConsumer(channe);
        //    consumer.ReceivedAsync += Consumer_Recieved;
        //    {

        //    }

        //}

        public static void Consumer_Recieved(object sender, BasicDeliverEventArgs e)
        {
            string body = Encoding.UTF8.GetString(e.Body.ToArray());
            var message = JsonConvert.DeserializeObject(body);
            

            // báo với Rabbit rằng consumer đã xử lý và bạn có thể xoá message đi
            //channel.BasicAck(e.DeliveryTag, false);
            // từ trối message 
            //channel.BasicNack(e.DeliveryTag, false, true);
        }

        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = "writer")]
        public async Task<IActionResult> UpdateWalkDifficultyAsync(Guid id, 
            Models.DTO.UpdateWalkDifficultyRequest updateWalkDifficultyRequest)
        {
            // Validate the incoming request
            //if (!ValidateUpdateWalkDifficultyAsync(updateWalkDifficultyRequest))
            //{
            //    return BadRequest(ModelState);
            //}

            // Convert DTO to Domiain Model
            var walkDifficultyDomain = new Models.Domain.WalkDifficulty
            {
                Code = updateWalkDifficultyRequest.Code
            };

            // Call repository to update
            walkDifficultyDomain = await walkDifficultyRepository.UpdateAsync(id, walkDifficultyDomain);

            if (walkDifficultyDomain == null)
            {
                return NotFound();
            }

            // Convert Domain to DTO
            var walkDifficultyDTO = mapper.Map<Models.DTO.WalkDifficulty>(walkDifficultyDomain);

            // Return response
            return Ok(walkDifficultyDTO);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "writer")]
        public async Task<IActionResult> DeleteWalkDifficulty(Guid id)
        {
            var walkDifficultyDomain = await walkDifficultyRepository.DeleteAsync(id);
            if(walkDifficultyDomain == null)
            {
                return NotFound();
            }

            // Convert to DTO
            var walkDifficultyDTO = mapper.Map<Models.DTO.WalkDifficulty>(walkDifficultyDomain);
            return Ok(walkDifficultyDTO);
        }

        #region Private methods

        private bool ValidateAddWalkDifficultyAsync(Models.DTO.AddWalkDifficultyRequest addWalkDifficultyRequest)
        {
            if (addWalkDifficultyRequest == null)
            {
                ModelState.AddModelError(nameof(addWalkDifficultyRequest),
                    $"{nameof(addWalkDifficultyRequest)} is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(addWalkDifficultyRequest.Code))
            {
                ModelState.AddModelError(nameof(addWalkDifficultyRequest.Code),
                    $"{nameof(addWalkDifficultyRequest.Code)} is required.");
            }

            if (ModelState.ErrorCount > 0)
            {
                return false;
            }

            return true;
        }


        private bool ValidateUpdateWalkDifficultyAsync(Models.DTO.UpdateWalkDifficultyRequest updateWalkDifficultyRequest)
        {
            if (updateWalkDifficultyRequest == null)
            {
                ModelState.AddModelError(nameof(updateWalkDifficultyRequest),
                    $"{nameof(updateWalkDifficultyRequest)} is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(updateWalkDifficultyRequest.Code))
            {
                ModelState.AddModelError(nameof(updateWalkDifficultyRequest.Code),
                    $"{nameof(updateWalkDifficultyRequest.Code)} is required.");
            }

            if (ModelState.ErrorCount > 0)
            {
                return false;
            }

            return true;
        }
        #endregion

    }
}
