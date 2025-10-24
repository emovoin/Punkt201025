namespace Punkt201025.CQRS.DTO
{
    public class GroupApplicationContact
    {
        public int id { get; set; }
        public int application_id {  get; set; }

        public string contact_name { get; set; }
        public string contact_email { get; set; }

        public string contact_phone { get; set; }

        public string organization { get; set; }
    }
}
