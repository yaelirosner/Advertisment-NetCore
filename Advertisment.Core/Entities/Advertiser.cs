using System.ComponentModel.DataAnnotations;

namespace Advertisment.Core.Entities
{
    public class Advertiser
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public Route? Route { get; set; }
        public int sumGeneralLikes { get; set; }

        // הוסף את השדה הזה
        public int UserId { get; set; }
        // זה נשאר לניווט (Navigation Property)
        public User user { get; set; }
    }
}
