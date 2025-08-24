using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.CompilerServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Manager_assignment_
{
    public partial class ManagerDashboard : UserControl
    {
        private reciption2.Form1 _parentForm;
        SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["CS"].ToString());

        public ManagerDashboard(reciption2.Form1 parentForm)
        {
            InitializeComponent();
            _parentForm = parentForm;
        }


        private void btnAddStaff_Click(object sender, EventArgs e)
        {
            AddStaff ad = new AddStaff();
            ad.ShowDialog();
        }

        private void btnDeleteStaff_Click(object sender, EventArgs e)
        {
            DeleteStaff Ds = new DeleteStaff();
            Ds.ShowDialog();
        }

        private void btnAddFacility_Click(object sender, EventArgs e)
        {
            AddFacility af = new AddFacility();
            af.ShowDialog();
        }

        private void btnDeleteFacility_Click(object sender, EventArgs e)
        {
            DeleteFacility df = new DeleteFacility();
            df.ShowDialog();
        }

        private void btnEditFacility_Click(object sender, EventArgs e)
        {
            UpdateFacility af = new UpdateFacility();
            af.ShowDialog();
        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            AssignSchedule assignSc = new AssignSchedule();
            assignSc.ShowDialog();
        }

        private void btnEquipmentRequests_Click(object sender, EventArgs e)
        {
            ApproveRequest ar = new ApproveRequest();
            ar.ShowDialog();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            _parentForm.LoadPage(new reciption2.LOG_IN(_parentForm));
        }
    }
    public class Staff
    {
        private string staffName;
        private string password;
        private string phone;
        private string email;
        private string role;
        SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["CS"].ToString());


        public Staff(string staffName, string password, string phone, string email, string role)
        {
            this.staffName = staffName;
            this.password = password;
            this.phone = phone;
            this.email = email;
            this.role = role;
        }
        public Staff(string staffName)
        {
            this.staffName = staffName;
        }

        public string Password { set => password = value; }
        public string Phone { get => phone; set => phone = value; }
        public string Email { get => email; set => email = value; }
        public string Role { get => role; set => role = value; }
        public string StaffName { get => staffName; set => staffName = value; }
        public string addStaff()
        {
            string status;         
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(staffName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(role) || string.IsNullOrWhiteSpace(phone))
            { return "Please fill in all the details"; }
                    
            connect.Open();
            SqlCommand command = new SqlCommand("insert into users(username, password, phone, email, role) values (@username, @password, @phone, @email, @role)", connect);

            command.Parameters.AddWithValue("@username", StaffName);
            command.Parameters.AddWithValue("@password", password);
            command.Parameters.AddWithValue("@phone", Phone);
            command.Parameters.AddWithValue("@email", Email);
            command.Parameters.AddWithValue("@role", Role);

            int i = command.ExecuteNonQuery();
            if (i != 0)
                status = "New Staff has been added successfully";
            else
                status = "Failed to add new staff";
            connect.Close();
            return status;
            
            
        }
        public string DeleteStaff()
        {
            string status;
            if (string.IsNullOrWhiteSpace(staffName))
            {
                return "Staff name is required for deletion";
            }
            if (string.IsNullOrWhiteSpace(staffName))
            return "Staff name is required for deletion";
            
            connect.Open();
            SqlCommand command = new SqlCommand("delete from users where username = @username", connect);

            command.Parameters.AddWithValue("@username", StaffName);

            int i = command.ExecuteNonQuery();
            if (i != 0)
                status = "Staff has been removed successfully";
            else
                status = "Failed to delete staff";
            connect.Close();
            return status;
            

        }

    }
    public class Facilities
    {
        private string facilityID;
        private string facilityName;
        private string details;
        private string type;
        private string rate;
        private string location;
        private string university;
        static SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["CS"].ToString());
        public Facilities(string facilityName, string details, string type, string rate, string location, string university)
        {
            this.facilityName = facilityName;
            this.details = details;
            this.type = type;
            this.rate = rate;
            this.location = location;
            this.university = university;
        }
        public Facilities(string facilityID, string facilityName, string details, string type, string rate, string location, string university)
        {
            this.facilityID = facilityID;
            this.facilityName = facilityName;
            this.details = details;
            this.type = type;
            this.rate = rate;
            this.location = location;
            this.university = university;
        }
        public Facilities(string facilityID)
        {
            this.facilityID = facilityID;
        }


        public string Details { get => details; set => details = value; }
        public string Type { get => type; set => type = value; }
        public string Rate { get => rate; set => rate = value; }
        public string Location { get => location; set => location = value; }
        public string University { get => university; set => university = value; }

        public string addFacility() {
            string stat;
            if (string.IsNullOrWhiteSpace(facilityName) || string.IsNullOrWhiteSpace(location) ||
                          string.IsNullOrWhiteSpace(university) || string.IsNullOrWhiteSpace(type) ||
                          string.IsNullOrWhiteSpace(rate))
            {
                return "Facility name, location, university, type, and rate are all required";
            }
            connect.Open();
            SqlCommand command = new SqlCommand("insert into facilities(facilityName, details, type, rate, location, university) values (@facilityName, @details, @type, @rate, @location, @university)", connect);
            command.Parameters.AddWithValue("@facilityName", facilityName);
            command.Parameters.AddWithValue("@details", details);
            command.Parameters.AddWithValue("@type", type);
            command.Parameters.AddWithValue("@rate", rate);
            command.Parameters.AddWithValue("@location", location);
            command.Parameters.AddWithValue("@university", university);

            int i = command.ExecuteNonQuery();
            if (i != 0)
                stat = "Facility has been added successfully";
            else
                stat = "Failed to add facility";
            connect.Close();
            return stat;
        }
        public static List<string> GetAllFacilityIDs()
        {
            List<string> facilityIDs = new List<string>();
            connect.Open();
            SqlCommand command = new SqlCommand("SELECT facilityID FROM facilities", connect);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                facilityIDs.Add(reader[0].ToString());
            }

            reader.Close();

            connect.Close();
            return facilityIDs;


        }
        public string DeleteFacility()
        {
            string stat;
            if (string.IsNullOrWhiteSpace(facilityID))
            {
                return "FacilityID required";
            }

            try
            {
                connect.Open();

                SqlCommand deleteChild = new SqlCommand("DELETE FROM booking WHERE facilityID = @facilityID", connect);
                deleteChild.Parameters.AddWithValue("@facilityID", facilityID);
                deleteChild.ExecuteNonQuery();

                SqlCommand deleteChild2 = new SqlCommand("DELETE FROM staffSchedule WHERE facilityID = @facilityID", connect);
                deleteChild2.Parameters.AddWithValue("@facilityID", facilityID);
                deleteChild2.ExecuteNonQuery();

                SqlCommand deleteChild3 = new SqlCommand("DELETE FROM review WHERE facilityID = @facilityID", connect);
                deleteChild3.Parameters.AddWithValue("@facilityID", facilityID);
                deleteChild3.ExecuteNonQuery();

                SqlCommand command = new SqlCommand("DELETE FROM facilities WHERE facilityID = @facilityID", connect);
                command.Parameters.AddWithValue("@facilityID", facilityID);
                int i = command.ExecuteNonQuery();

                if (i != 0)
                    stat = "Facility has been deleted successfully";
                else
                    stat = "Failed to delete facility";

                connect.Close();
                return stat;
            }
            catch (Exception ex)
            {
                connect.Close();
                return $"Error: {ex.Message}";
            }
        }
        public static ArrayList viewFacilities()
        {
            ArrayList fc = new ArrayList();
            connect.Open();
            SqlCommand command = new SqlCommand("select facilityName, location, university from facilities", connect);
            SqlDataReader read = command.ExecuteReader();
            while (read.Read())
            {
                string row ="Name "+ read.GetString(0) +Environment.NewLine+ "Location: " + read.GetString(1) + Environment.NewLine+  "University: " + read.GetString(2)
                    + Environment.NewLine+ "__________________"+Environment.NewLine;
                fc.Add(row);

            }
            connect.Close();
            return fc;
        }
        public static ArrayList viewAllFacilityDetails()
        {
            ArrayList fc = new ArrayList();
            connect.Open();
            SqlCommand command = new SqlCommand("select facilityID, facilityName, location, university, type, rate, details from facilities", connect);
            SqlDataReader read = command.ExecuteReader();
            while (read.Read())
            {
                string row = "FacilityID: " + read[0].ToString()
                + Environment.NewLine + "Name: " + read[1].ToString()
                + Environment.NewLine + "Location: " + read[2].ToString()
                + Environment.NewLine + "University: " + read[3].ToString()
                + Environment.NewLine + "Type: " + read[4].ToString()
                + Environment.NewLine + "Rate: " + read[5].ToString()
                + Environment.NewLine + "Details: " + read[6].ToString()
                + Environment.NewLine + "__________________" + Environment.NewLine;



                fc.Add(row);

            }
            connect.Close();
            return fc;
        }
        public string updateFacility()
        {
            string stat;
            if (string.IsNullOrWhiteSpace(facilityID))
            {
                return "Facility ID is required for update";
            }
            connect.Open();
            List<string> updateFacility = new List<string>();
            if (!string.IsNullOrEmpty(details))
                updateFacility.Add("details = @details");
            if (!string.IsNullOrEmpty(type))
                updateFacility.Add("type = @type");
            if (!string.IsNullOrEmpty(rate))
                updateFacility.Add("rate = @rate");
            if (!string.IsNullOrEmpty(location))
                updateFacility.Add("location = @location");
            if (!string.IsNullOrEmpty(facilityName))
                updateFacility.Add("facilityName = @facilityName");
            if (!string.IsNullOrEmpty(university))
                updateFacility.Add("university = @university");


            if (updateFacility.Count == 0)
            {
                
                MessageBox.Show("please fill in at least one field");
            }
            SqlCommand command = new SqlCommand($"update facilities SET {string.Join(",", updateFacility)} where facilityID = @facilityID", connect);
            command.Parameters.AddWithValue("@facilityID", facilityID);
            

            if (!string.IsNullOrEmpty(details))
                command.Parameters.AddWithValue("@details", details);
            if (!string.IsNullOrEmpty(type))
                command.Parameters.AddWithValue("@type", type);
            if (!string.IsNullOrEmpty(location))
                command.Parameters.AddWithValue("@location", location);
            if (!string.IsNullOrEmpty(rate))
                command.Parameters.AddWithValue("@rate", rate);
            if (!string.IsNullOrEmpty(facilityName))
                command.Parameters.AddWithValue("@facilityName", facilityName);
            if (!string.IsNullOrEmpty(university))
                command.Parameters.AddWithValue("@university", university);
            int i = command.ExecuteNonQuery();
            if (i != 0)
                stat = "Facility has been edited successfully";
            else
                stat = "Failed to edit facility";
            connect.Close();
            return stat;
        }


    }
    public class StaffSchedule
    {
        
        private DateTime scheduleDateTime;
        private string staffID;
        private string facilityID;
        private string status;
        
        static SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["CS"].ToString());

        
        public string StaffID { get => staffID; set => staffID = value; }
        public string FacilityID { get => facilityID; set => facilityID = value; }
        public string Status { get => status; set => status = value; }
        public DateTime ScheduleDateTime { get => scheduleDateTime; set => scheduleDateTime = value; }

        public StaffSchedule(DateTime scheduleDateTime, string staffID, string facilityID, string status)
        {
            
            this.scheduleDateTime = scheduleDateTime;
            this.staffID = staffID;
            this.facilityID = facilityID;
            this.status = status;
            
        }
        public StaffSchedule(string scheduleDateTime, string staffID, string facilityID, string status)
        {
            if (DateTime.TryParse(scheduleDateTime, out DateTime parsedDateTime))
            {
                this.scheduleDateTime = parsedDateTime;
            }
            else
            {
                throw new ArgumentException("Invalid date format");
            }
            this.staffID = staffID;
            this.facilityID = facilityID;
            this.status = status;
        }
        public string assignSchedule()
        {
            string stat;
            if (string.IsNullOrWhiteSpace(staffID) || string.IsNullOrWhiteSpace(facilityID))
            {
                return "Staff ID and Facility ID are required";
            }
            connect.Open();
            SqlCommand command = new SqlCommand("insert into staffSchedule(scheduleDateTime, userID, facilityID, status) values (@scheduleDateTime, @userID, @facilityID, @status)", connect);

            
            command.Parameters.AddWithValue("@scheduleDateTime",scheduleDateTime);
            command.Parameters.AddWithValue("@userID", staffID);
            command.Parameters.AddWithValue("@facilityID", facilityID);
            command.Parameters.AddWithValue("@status", status);

            int i = command.ExecuteNonQuery();
            if (i != 0)
                stat = "New Schedule has been assigned successfully";
            else
                stat = "Failed to assign new schedule";
            connect.Close();
            return stat;

        }
        public static ArrayList viewStaff()
        {
            ArrayList sl = new ArrayList();
            connect.Open();
            SqlCommand command = new SqlCommand("select userID, username, phone, email from users where role = @role ", connect);
            command.Parameters.AddWithValue("@role","Maintenance" );
            SqlDataReader read = command.ExecuteReader();
            while (read.Read())
            {
                string row = "userID: " + read[0].ToString() + Environment.NewLine +
                "Staff Name: " + read[1].ToString() + Environment.NewLine +
                "Phone Number: " + read[2].ToString() + Environment.NewLine +
                "email: " + read[3].ToString() + Environment.NewLine +
                "__________________" + Environment.NewLine;
                sl.Add(row);


            }
            connect.Close();
            return sl;
        }
        public static ArrayList viewAllFacilityDetails()
        {
            ArrayList fc = new ArrayList();
            connect.Open();
            SqlCommand command = new SqlCommand("select facilityID, facilityName, location, university, type, rate, details from facilities", connect);
            SqlDataReader read = command.ExecuteReader();
            while (read.Read())
            {
                string row = "FacilityID: " + read[0].ToString()
                + Environment.NewLine + "Name: " + read[1].ToString()
                + Environment.NewLine + "Location: " + read[2].ToString()
                + Environment.NewLine + "University: " + read[3].ToString()
                + Environment.NewLine + "Type: " + read[4].ToString()
                + Environment.NewLine + "Rate: " + read[5].ToString()
                + Environment.NewLine + "Details: " + read[6].ToString()
                + Environment.NewLine + "__________________" + Environment.NewLine;



                fc.Add(row);

            }
            connect.Close();
            return fc;
        }

    }
    public class RepairRequestApproval
    {
        private string requestID;
        private string status;
        static SqlConnection connect = new SqlConnection(ConfigurationManager.ConnectionStrings["CS"].ToString());


        public RepairRequestApproval(string requestID, string status)
        {

            this.requestID = requestID;
            this.status = status;

        }

        

        public string Status { get => status; set => status = value; }
        public string ApproveDeclineRequest()
        {
            string stat;
            if (string.IsNullOrWhiteSpace(requestID) || string.IsNullOrWhiteSpace(status))
            {
                return "Request ID and status are required";
            }
            connect.Open();
            SqlCommand command = new SqlCommand("update repairRequest SET status = @status where requestID = @requestID", connect);

            command.Parameters.AddWithValue("@status", status);
            command.Parameters.AddWithValue("@requestID", requestID);

            int i = command.ExecuteNonQuery();
            if (i != 0)
                stat = "Status has been updated successfully successfully";
            else
                stat = "Failed to update status";
            connect.Close();
            return stat;

        }
        public static ArrayList viewRequests()
        {
            ArrayList vr = new ArrayList();
            connect.Open();
            SqlCommand command = new SqlCommand("SELECT requestID, maintenanceStaffID, requesterID, requestDate, status FROM repairRequest", connect);
            SqlDataReader read = command.ExecuteReader();

            while (read.Read())
            {
                string row = "Request ID: " + read[0].ToString()
                    + Environment.NewLine + "Maintenance Staff ID: " + read[1].ToString()
                    + Environment.NewLine + "Requester ID: " + read[2].ToString()
                    + Environment.NewLine + "Request Date: " + Convert.ToDateTime(read[3]).ToString("yyyy-MM-dd")
                    + Environment.NewLine + "Status: " + read[4].ToString()
                    + Environment.NewLine + "__________________" + Environment.NewLine;

                vr.Add(row);
            }

            connect.Close();
            return vr;
        }
        public static List<string> GetAllRequestIDs()
        {
            List<string> requestIDs = new List<string>();
            connect.Open();
            SqlCommand command = new SqlCommand("SELECT requestID FROM repairRequest", connect);
            SqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                requestIDs.Add(reader[0].ToString());
            }

            reader.Close();

            connect.Close();
            return requestIDs;


        }
    }
}
