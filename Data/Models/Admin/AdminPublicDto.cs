using ChatBoti8aAPI.Data.Models.User;

namespace ChatBoti8aAPI.Data.Models.Admin
{
    public class AdminPublicDto: UserPublicDto
    {
        public string EnterpriseName { get; set; }
    }
}
