using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace StudentRole
{
    public class StudentCtx
    {
        public int UserID { get; set; }
        public string Name { get; set; } = "";
        public string Role { get; set; } = "";   // add role if you need
    }
}
