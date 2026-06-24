using ChatBoti8aAPI.Data.Entities;

namespace ChatBoti8aAPI.Data.Models.Property
{
    public class PropertyPublicDto:PropertyDto
    {
        public string? WspUserName { get; set; }
        public string? WspUserLastName { get; set; }
        public string? WspUserPhoneNumber { get; set; }
    }
}
