using DataLayer.Entities.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer.Entities.Chats
{
   public class Chat :BaseEntity
    {
        public string ChatBody { get; set; }
        public long UserId { get; set; }
        public long GroupId { get; set; }

        #region Relations

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("GroupId")]
        public ChatGroup ChatGroup { get; set; }
        #endregion
    }
}
