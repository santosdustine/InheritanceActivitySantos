using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceActivity
{
    public class User
    {
        private string user_id;
        protected string user_password;

        public User(string id, string pass)
        {
            this.user_id = id;
            this.user_password = pass;
        }

        public bool VerifyLogin(string id, string pass)
        {
            return Equals(this.user_id, this.user_password);
        }

        public void updatePassword(string newPassword)
        {
            this.user_password = newPassword;
        }
    }


}
