using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using System;
using System.IO;

namespace GestionBibliotheque.Pages.crud_pages
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public IFormFile PdfFile { get; set; }
        [BindProperty]
        public IFormFile? PhotoFile { get; set; }


        [BindProperty(SupportsGet = true)]
        public string Type { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        public dynamic Item { get; set; } // Objet générique pour l'édition

        private readonly string connectionString =
            "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=GestBibliotheque;Integrated Security=True;TrustServerCertificate=True;";

        public void OnGet()
        {
            using SqlConnection con = new(connectionString);
            con.Open();

            if (Type == "livre")
            {
                using SqlCommand cmd = new("SELECT * FROM Livres WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", Id);
                using var rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    Item = new
                    {
                        Id = rd.GetInt32(0),
                        Titre = rd.GetString(1),
                        Auteur = rd.GetString(2),
                        Categorie = rd.GetString(3),
                        Date = rd.GetString(4),
                        Prix = rd.GetInt32(5),
                        PdfPath = rd.IsDBNull(6) ? null : rd.GetString(6),
                        Photo = rd.IsDBNull(7) ? null : rd.GetString(7)
                    };
                }
            }
            else if (Type == "user")
            {
                using SqlCommand cmd = new("SELECT * FROM Utilisateurs WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", Id);
                using var rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    Item = new
                    {
                        Id = rd.GetInt32(0),
                        Nom = rd.GetString(1),
                        Email = rd.GetString(2),
                        Role = rd.GetString(4)
                    };
                }
            }
            else if (Type == "commande")
            {
                using SqlCommand cmd = new("SELECT * FROM Commandes WHERE id=@id", con);
                cmd.Parameters.AddWithValue("@id", Id);
                using var rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    Item = new
                    {
                        Id = rd.GetInt32(0),
                        UserId = rd.GetInt32(1),
                        LivreId = rd.GetInt32(2),
                        Statut = rd.GetString(4)
                    };
                }
            }
        }

        public IActionResult OnPost()
        {
            using SqlConnection con = new(connectionString);
            con.Open();

            if (Type == "livre")
            {
                string titre = Request.Form["Titre"];
                string auteur = Request.Form["Auteur"];
                string categorie = Request.Form["Categorie"];
                DateTime date = DateTime.Parse(Request.Form["Date"]);
                int prix = int.Parse(Request.Form["Prix"]);

                string pdfName = null;

                if (PdfFile != null)
                {
                    string uploadFolder = Path.Combine("wwwroot", "uploads", "books");
                    if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

                    pdfName = Guid.NewGuid() + Path.GetExtension(PdfFile.FileName);
                    string filePath = Path.Combine(uploadFolder, pdfName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    PdfFile.CopyTo(stream);
                }
                string? photoName = null;

                if (PhotoFile != null)
                {
                    string photoFolder = Path.Combine("wwwroot/uploads/books/photos");
                    if (!Directory.Exists(photoFolder)) Directory.CreateDirectory(photoFolder);

                    photoName = Guid.NewGuid() + Path.GetExtension(PhotoFile.FileName);
                    string filePath = Path.Combine(photoFolder, photoName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    PhotoFile.CopyTo(stream);
                }


                string sql = "UPDATE Livres SET Titre=@t, Auteur=@a, Categorie=@c, Date=@d, Prix=@p"
                   + (pdfName != null ? ", PdfPath=@pdf" : "")
                   + (photoName != null ? ", Photo=@photo" : "")
                   + " WHERE id=@id";


                using SqlCommand cmd = new(sql, con);
                cmd.Parameters.AddWithValue("@t", titre);
                cmd.Parameters.AddWithValue("@a", auteur);
                cmd.Parameters.AddWithValue("@c", categorie);
                cmd.Parameters.AddWithValue("@d", date);
                cmd.Parameters.AddWithValue("@p", prix);
                if (pdfName != null) cmd.Parameters.AddWithValue("@pdf", pdfName);
                cmd.Parameters.AddWithValue("@id", Id);
                if (photoName != null)
                    cmd.Parameters.AddWithValue("@photo", photoName);

                cmd.ExecuteNonQuery();
            }
            else if (Type == "user")
            {
                string nom = Request.Form["Nom"];
                string email = Request.Form["Email"];
                string role = Request.Form["Role"];

                string sql = "UPDATE Utilisateurs SET Nom=@nom, Email=@email, Role=@role WHERE id=@id";
                using SqlCommand cmd = new(sql, con);
                cmd.Parameters.AddWithValue("@nom", nom);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@id", Id);
                cmd.ExecuteNonQuery();
            }
            else if (Type == "commande")
            {
                int userId = int.Parse(Request.Form["UserId"]);
                int livreId = int.Parse(Request.Form["LivreId"]);
                string statut = Request.Form["Statut"];

                string sql = "UPDATE Commandes SET idUser=@user, idLivre=@livre, Statut=@statut WHERE id=@id";
                using SqlCommand cmd = new(sql, con);
                cmd.Parameters.AddWithValue("@user", userId);
                cmd.Parameters.AddWithValue("@livre", livreId);
                cmd.Parameters.AddWithValue("@statut", statut);
                cmd.Parameters.AddWithValue("@id", Id);
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage($"/pages_principal/{(Type == "livre" ? "Livres" : Type == "user" ? "Users" : "Commandes")}");
        }
    }
}
