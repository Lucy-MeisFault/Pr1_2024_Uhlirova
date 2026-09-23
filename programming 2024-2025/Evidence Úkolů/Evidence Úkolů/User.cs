using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Evidence_Úkolů
{
    internal class User
    {
        private string username;
        private string password;
        private List<Task> tasks;

        public string Username
        {
            get { return username; }
            set { username = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }
        public List<Task> Tasks
        {
            get { return tasks; }
            set { tasks = value; }
        }
        public User(string username, string password)
        {
            this.username = username;
            this.password = password;
            this.tasks = new List<Task>();
        }

        public override string ToString()
        {
            return username;
        }
    }

}
