using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace GestionBibliotheque.Pages.crud_pages
{
    public class DeleteModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Type { get; set; }

        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        private readonly string connectionString =
            "Data Source=localhost\\SQLEXPRESS01;Initial Catalog=GestBibliotheque;Integrated Security=True;TrustServerCertificate=True;";

        public IActionResult OnGet()
        {
            using SqlConnection con = new(connectionString);
            con.Open();

            string sql = Type switch
            {
                "livre" => "DELETE FROM Panier WHERE IdLivre=@id; DELETE FROM Commandes WHERE LivreId=@id; DELETE FROM Livres WHERE id=@id",
                "user" => "DELETE FROM Panier WHERE IdUser=@id; DELETE FROM Commandes WHERE UserId=@id; DELETE FROM Utilisateurs WHERE id=@id",
                "commande" => "DELETE FROM Commandes WHERE id=@id",
                "panier" => "DELETE FROM Panier WHERE id=@id",
                _ => null
            };


            if (sql != null)
            {
                using SqlCommand cmd = new(sql, con);
                cmd.Parameters.AddWithValue("@id", Id);
                cmd.ExecuteNonQuery();
            }

            return RedirectToPage($"/pages_principal/{(Type == "panier" ? "Commandes" : Type == "livre" ? "Livres" : Type == "user" ? "Users" : "Commandes")}");

        }
    }
}
