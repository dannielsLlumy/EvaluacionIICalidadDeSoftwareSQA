using System.Collections.Generic;
using System.Xml.Linq;

namespace RandomUserResponse.Models
{
    public class RandomUserResponse
    {
        public List<RandomUserResult>? results { get; set; }
        public object? info { get; set; }
    }
    public class RandomUserResult
    {
        public Name? name { get; set; }
        public Picture? picture { get; set; }
        public string? email { get; set; }
        public string? phone { get; set; }
        public Login? login { get; set; }
        public Location? location { get; set; }
    }

    public class Name { public string? title { get; set; } public string? first { get; set; } public string? last { get; set; } }
    public class Picture { public string? large { get; set; } public string? medium { get; set; } public string? thumbnail { get; set; } }
    public class Login { public string? uuid { get; set; } public string? username { get; set; } }
    public class Location { public Street? street { get; set; } public string? country { get; set; } }
    public class Street { public int? number { get; set; } public string? name { get; set; } }
}