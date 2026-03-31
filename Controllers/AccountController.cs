using Microsoft.AspNetCore.Mvc;
using MiniStore.Models;
using Microsoft.Data.SqlClient;
using BC=BCrypt.Net.BCrypt;

public class AccountController : Controller
{
    private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name='SQL Server Management Studio';Command Timeout=0";

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

[HttpPost]
public IActionResult Register(Customer customer)
{
    // ၁။ Model Validation စည်းကမ်းချက်တွေနဲ့ ကိုက်ညီမှ Database ထဲ သိမ်းမယ်
    if (ModelState.IsValid)
    {
        // Password ကို Hash လုပ်မယ်
        string hashedPassword = BC.HashPassword(customer.Password);

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            // Email ထပ်နေခြင်း ရှိမရှိ အရင်စစ်ဆေးပါ (ပိုမိုကောင်းမွန်သော လုံခြုံရေးအတွက်)
            string checkQuery = "SELECT COUNT(*) FROM Customers WHERE Email = @email";
            SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
            checkCmd.Parameters.AddWithValue("@email", customer.Email);
            
            conn.Open();
            int count = (int)checkCmd.ExecuteScalar();
            if (count > 0)
            {
                ModelState.AddModelError("Email", "ဤ Email ဖြင့် အကောင့်ရှိနှင့်ပြီးသား ဖြစ်ပါသည်။");
                return View(customer);
            }

            // Database ထဲ သိမ်းဆည်းခြင်း
            string query = "INSERT INTO Customers (Name, Email, PasswordHash) VALUES (@name, @email, @pass)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@name", customer.Name);
            cmd.Parameters.AddWithValue("@email", customer.Email);
            cmd.Parameters.AddWithValue("@pass", hashedPassword);
            cmd.ExecuteNonQuery();
        }
        return RedirectToAction("Login");
    }

    // စည်းကမ်းချက်မကိုက်ညီရင် Register page မှာပဲ Error ပြန်ပြမယ်
    return View(customer);
}

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
public IActionResult Login(string email, string password)
{
    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
    {
        ViewBag.Error = "Email နှင့် Password ကို ပြည့်စုံစွာ ဖြည့်စွက်ပါ။";
        return View();
    }

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        // ၁။ ဒီ Email နဲ့ user ရှိမရှိ အရင်ရှာမယ်
        string query = "SELECT PasswordHash FROM Customers WHERE Email = @email";
        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@email", email);
        
        conn.Open();
        object result = cmd.ExecuteScalar();

        if (result == null) 
        {
            ViewBag.Error = "ဤ Email ဖြင့် အကောင့်ဖွင့်ထားခြင်း မရှိပါ။";
            return View();
        }

        string storedHash = result.ToString();

        // ၂။ Password မှန်မမှန် စစ်မယ်
        if (BC.Verify(password, storedHash))
        {
            return RedirectToAction("Index", "Home");
        }
        else
        {
            ViewBag.Error = "Password မှားယွင်းနေပါသည်။";
            return View();
        }
    }
}

}