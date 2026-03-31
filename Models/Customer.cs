using System.ComponentModel.DataAnnotations;

namespace MiniStore.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "နာမည်ရိုက်ထည့်ရန် လိုအပ်ပါသည်။")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Email ရိုက်ထည့်ရန် လိုအပ်ပါသည်။")]
    [EmailAddress(ErrorMessage = "Email Format မမှန်ကန်ပါ။")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Password ရိုက်ထည့်ရန် လိုအပ်ပါသည်။")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password သည် အနည်းဆုံး ၈ လုံး ရှိရပါမည်။")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", 
        ErrorMessage = "Password တွင် စာလုံးအကြီး၊ အသေး၊ ဂဏန်းနှင့် Special Character (@$!%*?&) အနည်းဆုံး တစ်လုံးစီ ပါဝင်ရပါမည်။")]
    public string Password { get; set; } = "";
}