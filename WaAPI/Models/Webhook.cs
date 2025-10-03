namespace WaAPI.Models
{
    public class Webhook
    {


        public string xid { get; set; }
        public List<Entry> entry { get; set; }


        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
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
