namespace Punkt201025.CQRS.DTO
{
    public class PersonalVisitor
    {
        public int id { get; set; }

        public int application_id {get;set;}

        public string last_name { get; set;}

        public string first_name { get; set; }
        public string phone { get; set; }
        public string email { get; set; }

        public string organization { get; set; }

        public DateOnly birth_date { get; set; }

        public string passport_series { get; set; }

        public string passport_number { get; set; }


    }
}
