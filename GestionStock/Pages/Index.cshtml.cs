using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;


namespace GestionBibliotheque.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty] public string Email { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";
        [BindProperty] public string Nom { get; set; } = "";

        public string UserName { get; set; } = "Utilisateur";

        private readonly string connectionString =
            "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=GestBibliotheque;Integrated Security=True;TrustServerCertificate=True;";

        public void OnGet()
        {
        }

        public IActionResult OnPostLogin(string Email, string Password)
        {
            using SqlConnection con = new(connectionString);
            con.Open();

            string sql = "SELECT Id, Nom, Email, Role FROM Utilisateurs WHERE Email=@Email AND PasswordHash=@Password";
            using SqlCommand cmd = new(sql, con);

            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Password", Password);

            using SqlDataReader rd = cmd.ExecuteReader();
            if (!rd.Read())
            {
                TempData["ErrorLogin"] = "Email ou mot de passe incorrect.";
                return Page();
            }

            int id = rd.GetInt32(0);

            HttpContext.Session.SetString("IdUser", id.ToString());
            HttpContext.Session.SetString("UserName", rd.GetString(1));
            HttpContext.Session.SetString("role", rd.GetString(3));

            string role = rd.GetString(3);

            return role == "user"
                ? RedirectToPage("/pages_principal/Users")
                : RedirectToPage("/pages_principal/AdminDashboard");
        }



        public IActionResult OnPostLogout()
        {
            HttpContext.Session.Clear(); // supprime toutes les sessions
            return RedirectToPage();      // recharge la page index
        }

        public IActionResult OnPostRegister()
        {
            using SqlConnection con = new(connectionString);
            con.Open();

            using SqlCommand checkCmd = new("SELECT COUNT(*) FROM Utilisateurs WHERE Email=@Email", con);
            checkCmd.Parameters.AddWithValue("@Email", Email);
            int exists = (int)checkCmd.ExecuteScalar();

            if (exists > 0)
            {
                TempData["ErrorRegister"] = "Cet email existe déjà";
                return Page();
            }

            using SqlCommand cmd = new("INSERT INTO Utilisateurs (Nom, Email, PasswordHash, Role) VALUES (@Nom,@Email,@Password,'user')", con);
            cmd.Parameters.AddWithValue("@Nom", Nom);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.ExecuteNonQuery();

            TempData["SuccessRegister"] = "Compte créé avec succès !";
            return Page();
        }
    }
}
