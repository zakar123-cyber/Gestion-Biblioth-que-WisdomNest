using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;


namespace GestionBibliotheque.Pages.pages_principal
{
    public class UsersModel : PageModel
    {
        // ======== ADMIN : Liste Utilisateurs ========
        public List<UserData> Users { get; set; } = new();

        // ======== UTILISATEUR : Liste Livres ========
        public List<LivreInfo> Livres { get; set; } = new();
        
        // ======== LIVRES GROUPES PAR GENRE ========
        public Dictionary<string, List<LivreInfo>> LivresByGenre { get; set; } = new();

        public string? ImagePath { get; set; }


        [BindProperty(SupportsGet = true)]
        public string Search { get; set; } = "";

        private readonly string connectionString =
            "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=GestBibliotheque;Integrated Security=True;TrustServerCertificate=True;";

        public IActionResult OnGet(bool decon)
        {
            //deconexion
            if (decon)
            {
                HttpContext.Session.Clear();      // Supprime la session
                return RedirectToPage("/Index");  // Retour accueil
            }

            string role = HttpContext.Session.GetString("role") ?? "";

            using SqlConnection con = new(connectionString);
            con.Open();

            // ============================================
            //               SECTION ADMIN
            // ============================================
            if (role == "admin")
            {
                string sqlUsers = "SELECT id, Nom, Email, Role FROM Utilisateurs where Role !='admin'";
                using SqlCommand cmd = new(sqlUsers, con);
                using SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    Users.Add(new UserData
                    {
                        Id = rd.GetInt32(0),
                        Nom = rd.GetString(1),
                        Email = rd.GetString(2),
                        Role = rd.GetString(3)
                    });
                }
            }

            // ============================================
            //               SECTION UTILISATEUR
            // ============================================
            if (role == "user")
            {
                string sqlBooks = @"
                    SELECT id, Titre, Auteur, Categorie, Date, Prix, PdfPath, Photo
                    FROM Livres
                    WHERE (@search='' 
                        OR Titre LIKE '%' + @search + '%'
                        OR Auteur LIKE '%' + @search + '%'
                        OR Categorie LIKE '%' + @search + '%')
                    ORDER BY Categorie, id DESC";

                using SqlCommand cmd2 = new(sqlBooks, con);
                cmd2.Parameters.AddWithValue("@search", Search ?? "");

                using SqlDataReader rd2 = cmd2.ExecuteReader();
                while (rd2.Read())
                {
                    var livre = new LivreInfo
                    {
                        id = rd2.GetInt32(0),
                        Titre = rd2.GetString(1),
                        Auteur = rd2.GetString(2),
                        Categorie = rd2.GetString(3),
                        Date = rd2.GetString(4),
                        Prix = rd2.GetInt32(5),
                        PdfPath = rd2.IsDBNull(6) ? null : rd2.GetString(6),
                        ImagePath = rd2.IsDBNull(7) ? null : rd2.GetString(7)
                    };
                    
                    Livres.Add(livre);
                    
                    // Grouper par genre
                    if (!LivresByGenre.ContainsKey(livre.Categorie))
                    {
                        LivresByGenre[livre.Categorie] = new List<LivreInfo>();
                    }
                    LivresByGenre[livre.Categorie].Add(livre);
                }

            }
                return Page();

        }
        public IActionResult OnPostAddToCart(int LivreId)
        {
            string idUser = HttpContext.Session.GetString("IdUser");
            if (idUser == null)
                return RedirectToPage("/Index");

            using SqlConnection con = new(connectionString);
            con.Open();

            // Verifier si deja dans le panier
            string check = "SELECT COUNT(*) FROM Panier WHERE IdUser=@u AND IdLivre=@l";
            using SqlCommand cmd = new(check, con);
            cmd.Parameters.AddWithValue("@u", idUser);
            cmd.Parameters.AddWithValue("@l", LivreId);

            int exist = (int)cmd.ExecuteScalar();

            if (exist == 0)
            {
                string insert = @"INSERT INTO Panier (IdUser, IdLivre, DateAjout) 
                          VALUES (@u, @l, GETDATE())";
                using SqlCommand cmd2 = new(insert, con);
                cmd2.Parameters.AddWithValue("@u", idUser);
                cmd2.Parameters.AddWithValue("@l", LivreId);
                cmd2.ExecuteNonQuery();
            }

            TempData["Success"] = "Livre ajoute au panier !";
            return RedirectToPage();
        }


    }


    // ================== MODELS ======================

    public class UserData
    {
        public int Id { get; set; }
        public string? Nom { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }


}
