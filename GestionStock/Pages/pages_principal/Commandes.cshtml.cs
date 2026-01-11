using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GestionBibliotheque.Pages.pages_principal
{
    public class CommandesModel : PageModel
    {
        public List<CommandeData> Commandes = new();
        public List<PanierItem> Panier = new();

        private readonly string connectionString =
            "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=GestBibliotheque;Integrated Security=True;TrustServerCertificate=True;";

        public IActionResult OnGet(int? add, int? delete, int? confirm, int? approve, int? pdf)
        {
            string? role = HttpContext.Session.GetString("role");
            int idUser = int.Parse(HttpContext.Session.GetString("IdUser") ?? "0");

            if (role != "admin" && idUser == 0)
            {
                TempData["PanierMsg"] = "Erreur : utilisateur non authentifie";
                return Redirect("/Index");
            }


            using SqlConnection con = new(connectionString);
            con.Open();

            // ------------------------------
            // ADD TO CART
            // ------------------------------
            if (add != null)
            {
                string sqlA = "INSERT INTO Panier (IdUser, IdLivre, DateAjout) VALUES (@u, @l, @d)";
                using SqlCommand cmdA = new(sqlA, con);
                cmdA.Parameters.AddWithValue("@u", idUser);
                cmdA.Parameters.AddWithValue("@l", add.Value);
                cmdA.Parameters.AddWithValue("@d",  DateTime.Today);

                cmdA.ExecuteNonQuery();

                TempData["PanierMsg"] = "Livre ajoute au panier";
                return Redirect("/pages_principal/Commandes");
            }

            // ------------------------------
            // REMOVE FROM CART
            // ------------------------------
            if (delete != null)
            {
                string sqlD = "DELETE FROM Panier WHERE Id=@id AND IdUser=@u";
                using SqlCommand cmdD = new(sqlD, con);
                cmdD.Parameters.AddWithValue("@id", delete.Value);
                cmdD.Parameters.AddWithValue("@u", idUser);
                cmdD.ExecuteNonQuery();

                TempData["PanierMsg"] = "Livre retire du panier";
                return Redirect("/pages_principal/Commandes");
            }
           
            if (approve != null && role == "admin")
            {
                string sqlU = "UPDATE Commandes SET Status = 'Confirmee' WHERE Id = @id";
                using SqlCommand cmdU = new(sqlU, con);
                cmdU.Parameters.AddWithValue("@id", approve.Value);
                cmdU.ExecuteNonQuery();

                TempData["PanierMsg"] = "Commande approuvee";
                return Redirect("/pages_principal/Commandes");
            }

            // ------------------------------
            // CONFIRM ORDER
            // ------------------------------
            if (confirm != null)
            {
                // Recuperer les items du panier
                string sqlP = "SELECT IdLivre FROM Panier WHERE IdUser=@u";
                using SqlCommand cmdP = new(sqlP, con);
                cmdP.Parameters.AddWithValue("@u", idUser);

                var rd = cmdP.ExecuteReader();
                List<int> livres = new();
                while (rd.Read()) livres.Add(rd.GetInt32(0));
                rd.Close();

                // Inserer chaque commande
                foreach (var idLivre in livres)
                {
                    // Recuperer le prix
                    string sqlPrix = "SELECT Prix FROM Livres WHERE Id=@id";
                    using SqlCommand cmdPrix = new(sqlPrix, con);
                    cmdPrix.Parameters.AddWithValue("@id", idLivre);

                    int prixLivre = (int)cmdPrix.ExecuteScalar();

                    // Inserer la commande AVEC le prix
                    string sqlC = @"INSERT INTO Commandes 
                        (UserId, LivreId, DateCommande, Prix, Status) 
                        VALUES (@u, @l, GETDATE(), @p, 'En attente')";

                    using SqlCommand cmdC = new(sqlC, con);
                    cmdC.Parameters.AddWithValue("@u", idUser);
                    cmdC.Parameters.AddWithValue("@l", idLivre);
                    cmdC.Parameters.AddWithValue("@p", prixLivre);

                    cmdC.ExecuteNonQuery();
                }

                // Vider le panier
                string sqlClear = "DELETE FROM Panier WHERE IdUser=@u";
                using SqlCommand cmdClear = new(sqlClear, con);
                cmdClear.Parameters.AddWithValue("@u", idUser);
                cmdClear.ExecuteNonQuery();

                TempData["PanierMsg"] = "Commande confirmee";
                return Redirect("/pages_principal/Commandes");
            }


            // ------------------------------
            // LOAD USER CART
            // ------------------------------
            if (role == "user")
            {
                string sqlPanier = @"
                    SELECT p.Id, l.Titre, l.Prix
                    FROM Panier p
                    JOIN Livres l ON p.IdLivre = l.Id
                    WHERE p.IdUser = @u";

                using SqlCommand cmdPanier = new(sqlPanier, con);
                cmdPanier.Parameters.AddWithValue("@u", idUser);

                var rdP = cmdPanier.ExecuteReader();
                while (rdP.Read())
                {
                    Panier.Add(new PanierItem
                    {
                        Id = rdP.GetInt32(0),
                        Titre = rdP.GetString(1),
                        Prix = rdP.GetInt32(2)
                    });
                }
                rdP.Close();
            }

            // ------------------------------
            // LOAD ADMIN COMMANDES
            // ------------------------------
            // Chargement des commandes avec JOIN pour obtenir email utilisateur et titre du livre
            string query = role == "admin"
             ? @"SELECT c.Id, c.UserId, c.LivreId, c.DateCommande, c.Prix, c.Status, l.PdfPath, u.Email, l.Titre
                FROM Commandes c
                JOIN Livres l ON c.LivreId = l.Id
                JOIN Utilisateurs u ON c.UserId = u.Id"
             : @"SELECT c.Id, c.UserId, c.LivreId, c.DateCommande, c.Prix, c.Status, l.PdfPath, u.Email, l.Titre
                FROM Commandes c
                JOIN Livres l ON c.LivreId = l.Id
                JOIN Utilisateurs u ON c.UserId = u.Id
                WHERE c.UserId=@u";


            using SqlCommand cmd = new(query, con);

            if (role != "admin")
                cmd.Parameters.AddWithValue("@u", idUser);

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Commandes.Add(new CommandeData
                {
                    Id = reader.GetInt32(0),
                    IdUser = reader.GetInt32(1),
                    IdLivre = reader.GetInt32(2),
                    DateCommande = reader.GetDateTime(3),
                    Prix = Convert.ToDecimal(reader[4]),
                    Status = reader.GetString(5),
                    PdfPath = reader.IsDBNull(6) ? null : reader.GetString(6),
                    UserEmail = reader.IsDBNull(7) ? "" : reader.GetString(7),
                    LivreTitle = reader.IsDBNull(8) ? "" : reader.GetString(8)
                });
            }

            reader.Close();


            return Page();
        }

        // ========================= MODELES =========================

        public class PanierItem
        {
            public int Id { get; set; }
            public string Titre { get; set; }
            public int Prix { get; set; }
        }

        public class CommandeData
        {
            public int Id { get; set; }
            public int IdUser { get; set; }
            public int IdLivre { get; set; }
            public DateTime DateCommande { get; set; }
            public decimal Prix { get; set; }
            public string Status { get; set; }
            public string? PdfPath { get; set; }
            public string UserEmail { get; set; } = "";
            public string LivreTitle { get; set; } = "";
        }
    }
}
