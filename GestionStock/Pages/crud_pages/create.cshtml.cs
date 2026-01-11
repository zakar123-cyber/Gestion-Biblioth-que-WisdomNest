using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System.IO;

namespace GestionBibliotheque.Pages.crud_pages
{
    public class CreateModel : PageModel
    {
        public string Type { get; set; }

        [BindProperty] public IFormFile? PdfFile { get; set; }
        [BindProperty] public IFormFile? PhotoFile { get; set; }


        private readonly string connectionString =
            "Data Source=localhost\\SQLEXPRESS01 ;Initial Catalog=GestBibliotheque;Integrated Security=True;TrustServerCertificate=True;";

        public void OnGet(string type)
        {
            Type = type;
        }

        public IActionResult OnPost(string type)
        {
            Type = type;
            using SqlConnection con = new(connectionString);
            con.Open();

            // -------- CRUD CREATE FOR LIVRES ----------
            if (type == "livre")
            {
                string titre = Request.Form["Titre"];
                string auteur = Request.Form["Auteur"];
                string cat = Request.Form["Categorie"];
                string date = Request.Form["Date"];
                int prix = int.Parse(Request.Form["Prix"]);

                string? pdfName = null;

                if (PdfFile != null)
                {
                    pdfName = Guid.NewGuid().ToString() + Path.GetExtension(PdfFile.FileName);
                    string filePath = Path.Combine("wwwroot/uploads/books", pdfName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    PdfFile.CopyTo(stream);
                }
                string? photoName = null;

                // PHOTO
                if (PhotoFile != null)
                {
                    string photoFolder = Path.Combine("wwwroot/uploads/books/photos");
                    if (!Directory.Exists(photoFolder))
                        Directory.CreateDirectory(photoFolder);

                    photoName = Guid.NewGuid().ToString() + Path.GetExtension(PhotoFile.FileName);
                    string filePath = Path.Combine(photoFolder, photoName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    PhotoFile.CopyTo(stream);
                }


                string sql = @"INSERT INTO Livres (Titre, Auteur, Categorie, Date, Prix, PdfPath, Photo)
                            VALUES (@t,@a,@c,@d,@p,@pdf,@photo)";

                SqlCommand cmd = new(sql, con);

                cmd.Parameters.AddWithValue("@t", titre);
                cmd.Parameters.AddWithValue("@a", auteur);
                cmd.Parameters.AddWithValue("@c", cat);
                cmd.Parameters.AddWithValue("@d", date);
                cmd.Parameters.AddWithValue("@p", prix);
                cmd.Parameters.AddWithValue("@pdf", (object?)pdfName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@photo", (object?)photoName ?? DBNull.Value);

                cmd.ExecuteNonQuery();
                return Redirect("/pages_principal/Livres");
            }

            // -------- CREATE USER ----------
            if (type == "user")
            {
                string nom = Request.Form["Nom"];
                string email = Request.Form["Email"];
                string pass = Request.Form["P"];
                string role = "user";

                string sql = "INSERT INTO Utilisateurs (Nom,Email,PasswordHash,Role) VALUES (@n,@e,@p,@r)";
                SqlCommand cmd = new(sql, con);

                cmd.Parameters.AddWithValue("@n", nom);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", pass);
                cmd.Parameters.AddWithValue("@r", role);

                cmd.ExecuteNonQuery();
                return Redirect("/pages_principal/Users");
            }

            // -------- CREATE COMMANDE ----------
            if (type == "commande")
            {
                int idUser = int.Parse(Request.Form["UserId"]);
                int idLivre = int.Parse(Request.Form["LivreId"]);

                // récupérer le prix du livre
                string sqlPrix = "SELECT Prix FROM Livres WHERE Id=@id";
                using SqlCommand cmdPrix = new(sqlPrix, con);
                cmdPrix.Parameters.AddWithValue("@id", idLivre);
                int prix = (int)cmdPrix.ExecuteScalar();

                // insertion de la commande
                string sql = "INSERT INTO Commandes (UserId, LivreId, Prix, Status) VALUES (@u, @l, @p, 'En attente')";
                SqlCommand cmd = new(sql, con);

                cmd.Parameters.AddWithValue("@u", idUser);
                cmd.Parameters.AddWithValue("@l", idLivre);
                cmd.Parameters.AddWithValue("@p", prix);

                cmd.ExecuteNonQuery();

                return Redirect("/pages_principal/Commandes");
            }


            // -------- CREATE PANIER ----------
            if (type == "panier")
            {
                int idUser = int.Parse(Request.Form["UserId"]);
                int idLivre = int.Parse(Request.Form["LivreId"]);

                string sql = "INSERT INTO Panier (UserId, LivreId, Quantite) VALUES (@u, @l, 1)";
                SqlCommand cmd = new(sql, con);

                cmd.Parameters.AddWithValue("@u", idUser);
                cmd.Parameters.AddWithValue("@l", idLivre);

                cmd.ExecuteNonQuery();
                return Redirect("/pages_principal/Commandes");
            }


            return Page();
        }
    }
}