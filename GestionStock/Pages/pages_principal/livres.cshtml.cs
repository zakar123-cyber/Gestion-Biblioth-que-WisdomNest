using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;


namespace GestionBibliotheque.Pages.pages_principal
{
    public class LivresModel : PageModel
    {
        public List<LivreInfo> listLivres { get; set; } = new();
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = "";

        private readonly string connectionString =
            "Data Source=localhost\\SQLEXPRESS01;" +
            "Initial Catalog=GestBibliotheque;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        public void OnGet()
        {
            try
            {
                using SqlConnection con = new(connectionString);
                con.Open();

                string sql = @"
                    SELECT id, Titre, Auteur, Categorie, Date, Prix, PdfPath
                    FROM Livres
                    WHERE 
                        (@search = '' 
                        OR Titre LIKE '%' + @search + '%' 
                        OR Auteur LIKE '%' + @search + '%' 
                        OR Categorie LIKE '%' + @search + '%' 
                        OR CONVERT(VARCHAR(10), Date, 103) LIKE '%' + @search + '%'
                        OR CAST(Prix AS VARCHAR(20)) LIKE '%' + @search + '%')
                    ORDER BY id";


                using SqlCommand cmd = new(sql, con);
                cmd.Parameters.Add(new SqlParameter("@search", SearchTerm ?? ""));

                using SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    listLivres.Add(new LivreInfo
                    {
                        id = rd.GetInt32(0),
                        Titre = rd.GetString(1),
                        Auteur = rd.GetString(2),
                        Categorie = rd.GetString(3),
                        Date = rd.GetString(4),
                        Prix = rd.GetInt32(5),
                        PdfPath = rd.IsDBNull(6) ? null : rd.GetString(6)
                    });
                }
            }
            catch (Exception ex)
            {
                listLivres.Add(new LivreInfo
                {
                    id = -1,
                    Titre = "ERREUR : " + ex.Message
                });
            }

        }
    }

    public class LivreInfo
    {
        public int id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public string Categorie { get; set; }
        public string Date { get; set; }
        public int Prix { get; set; }
        public string? PdfPath { get; set; }   // POUR LE TELECHARGEMENT
        public string? ImagePath { get; set; } // POUR L'AFFICHAGE DE LA COUVERTURE
    }
}
