using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace GestionBibliotheque.Pages.pages_principal
{
    public class AdminModel : PageModel
    {
        public int TotalLivres { get; set; } = 0;
        public int TotalUsers { get; set; } = 0;
        public int CommandesEnAttente { get; set; } = 0;

        private readonly string connectionString =
            "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=GestBibliotheque;Integrated Security=True;TrustServerCertificate=True;";

        // ====================== GET ======================
        public IActionResult OnGet(bool decon)
        {
            var role = HttpContext.Session.GetString("role");

            // Pas connecté ? afficher juste la page avec Form Login
            if (role != "admin")
                return Page();

            if (decon)
            {
                HttpContext.Session.Clear();      // Supprime toute la session
                return RedirectToPage("/Index");  // Retour à l'accueil
            }

            LoadDashboardData();
            return Page();
        }

        // ====================== POST LOGIN ======================
        public IActionResult OnPost(string username, string password)
        {
            string roleTrouve = "";

            using (var con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = "SELECT Role FROM Utilisateurs WHERE Nom = @u AND PasswordHash = @p";
                using (var cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);

                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        roleTrouve = result.ToString();
                    }
                }
            }

            // Vérification si utilisateur est admin
            if (roleTrouve == "admin")
            {
                HttpContext.Session.SetString("role", "admin");
                HttpContext.Session.SetString("username", username);

                return RedirectToPage("/pages_principal/Admin");
            }
            else if (roleTrouve == "user")
            {
                TempData["AdminError"] = "Vous n'êtes pas administrateur.";
                return RedirectToPage("/pages_principal/Admin");
            }

            // Aucun user trouvé
            TempData["AdminError"] = "Nom d'utilisateur ou mot de passe incorrect.";
            return RedirectToPage("/pages_principal/Admin");
        }


        // ====================== LOAD DATA ======================
        private void LoadDashboardData()
        {
            using var con = new SqlConnection(connectionString);
            con.Open();

            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Livres", con))
                TotalLivres = (int)cmd.ExecuteScalar();

            using (var cmd2 = new SqlCommand("SELECT COUNT(*) FROM Utilisateurs", con))
                TotalUsers = (int)cmd2.ExecuteScalar();

            using (var cmd3 = new SqlCommand("SELECT COUNT(*) FROM Commandes WHERE Status = 'En attente'", con))
                CommandesEnAttente = (int)cmd3.ExecuteScalar();
        }
        
        
        
    }
}
