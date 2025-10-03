using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WaAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using System.Reflection.Emit;
using System.Net;

namespace WaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebHooksController : ControllerBase
    {
        [HttpGet]
        public string get()
        {
            return "Get OK";
        }


        List<Webhook> Datas = new List<Webhook>();

        [HttpPost]
        public string Post([FromBody] Root result)
        {
            //result.entry.ch
            string json = System.Text.Json.JsonSerializer.Serialize(result);
            //string status = JsonConvert.DeserializeObject<Root>(myJsonResponse);
            // Console.WriteLine(json);
            return "Post OK";

        }

     
        public class Change
        {
            public string field { get; set; }
            public Value value { get; set; }
        }

        public class Conversation
        {
            public string id { get; set; }
            public Origin origin { get; set; }
            public object expiration_timestamp { get; set; }
        }

        public class Entry
        {
            public string id { get; set; }
            public int time { get; set; }
            public List<Change> changes { get; set; }
        }

        public class Metadata
        {
            public string phone_number_id { get; set; }
            public string display_phone_number { get; set; }
        }

        public class Origin
        {
            public string type { get; set; }
        }

        public class Pricing
        {
            public bool billable { get; set; }
            public string category { get; set; }
            public string pricing_model { get; set; }
        }

        public class Root
        {
            public string xid { get; set; }
            public List<Entry> entry { get; set; }
        }

        public class Status
        {
            public string id { get; set; }
            public object errors { get; set; }
            public string status { get; set; }
            public Pricing pricing { get; set; }
            public string timestamp { get; set; }
            public Conversation conversation { get; set; }
            public string recipient_id { get; set; }
        }

        public class Value
        {
            public Metadata metadata { get; set; }
            public List<Status> statuses { get; set; }
            public string messaging_product { get; set; }
        }


    }


}
