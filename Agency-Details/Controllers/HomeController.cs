using Agency_Details.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace Agency_Details.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public HomeController(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(AgencyDetails obj)
        {
            string conStr = _configuration.GetConnectionString("DefaultConnection");

            // Upload Logo
            if (obj.LogoFile != null && obj.LogoFile.Length > 0)
            {
                string uploadFolder = Path.Combine(_environment.WebRootPath, "serverImages");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(obj.LogoFile.FileName);

                string filePath = Path.Combine(uploadFolder, fileName);

                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    obj.LogoFile.CopyTo(stream);
                }

                obj.LogoUpload = "ServerImages/" + fileName;
            }

            // Hash Password
            obj.Password = BCrypt.Net.BCrypt.HashPassword(obj.Password);

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"INSERT INTO AgencyDetails
                        (
                            AgencyName,
                            OwnerName,
                            Email,
                            MobileNumber,
                            AlternateNumber,
                            StreetAddress,
                            OfficeNo,
                            Landmark,
                            District,
                            City,
                            State,
                            Pincode,
                            Country,
                            LogoUpload,
                            Password,
                            PanName,
                            PanNumber,
                            GstName,
                            GstNumber
                        )
                        VALUES
                        (
                            @AgencyName,
                            @OwnerName,
                            @Email,
                            @MobileNumber,
                            @AlternateNumber,
                            @StreetAddress,
                            @OfficeNo,
                            @Landmark,
                            @District,
                            @City,
                            @State,
                            @Pincode,
                            @Country,
                            @LogoUpload,
                            @Password,
                            @PanName,
                            @PanNumber,
                            @GstName,
                            @GstNumber
                        )";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@AgencyName", obj.AgencyName);
                cmd.Parameters.AddWithValue("@OwnerName", obj.OwnerName);
                cmd.Parameters.AddWithValue("@Email", obj.Email);
                cmd.Parameters.AddWithValue("@MobileNumber", obj.MobileNumber);
                cmd.Parameters.AddWithValue("@AlternateNumber", (object?)obj.AlternateNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@StreetAddress", (object?)obj.StreetAddress ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@OfficeNo", (object?)obj.OfficeNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Landmark", (object?)obj.Landmark ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@District", (object?)obj.District ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@City", (object?)obj.City ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@State", (object?)obj.State ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Pincode", (object?)obj.Pincode ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Country", (object?)obj.Country ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LogoUpload", (object?)obj.LogoUpload ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Password", obj.Password);
                cmd.Parameters.AddWithValue("@PanName", (object?)obj.PanName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PanNumber", (object?)obj.PanNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GstName", (object?)obj.GstName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@GstNumber", (object?)obj.GstNumber ?? DBNull.Value);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            TempData["Success"] = "Agency Registered Successfully.";

            return RedirectToAction("Thankyou");
        }

        public IActionResult Thankyou()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
