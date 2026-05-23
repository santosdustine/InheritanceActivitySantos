using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceActivity
{
    public  class Administrator : User
    {
        private string admin_name;
        private string student_id;

        public Administrator(string name, string id, string pass) : base(id, pass)
        {
            this.admin_name = name;
        }

        public void updatePassword(string newPassword)
        {
            this.user_password = newPassword;
        }
        public void updateName(string name)
        {
            this.admin_name = name;
        }

        public string getAdminName()
        {
            return this.admin_name;
        }
    }
}
