using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace AP3_AppliC.Services
{
    /// <summary>
    /// Service pour uploader des images vers ImgBB
    /// </summary>
    public class ImgBBService
    {
        private const string API_KEY = "995e4be81e2f890ac4daa74bfcf4f72b";
        private const string API_URL = "https://api.imgbb.com/1/upload";

        /// <summary>
        /// Upload une image de moniteur vers ImgBB
        /// </summary>
        /// <param name="imagePath">Chemin du fichier image</param>
        /// <returns>URL de l'image uploadée</returns>
        public static async Task<string> UploadImageMoniteur(string imagePath)
        {
            return await UploadImage(imagePath, "moniteurs");
        }

        /// <summary>
        /// Upload une image de véhicule vers ImgBB
        /// </summary>
        /// <param name="imagePath">Chemin du fichier image</param>
        /// <returns>URL de l'image uploadée</returns>
        public static async Task<string> UploadImageVehicule(string imagePath)
        {
            return await UploadImage(imagePath, "vehicules");
        }

        /// <summary>
        /// Upload une image vers ImgBB dans un album spécifique
        /// </summary>
        /// <param name="imagePath">Chemin du fichier image</param>
        /// <param name="albumName">Nom de l'album (moniteurs ou vehicules)</param>
        /// <returns>URL de l'image uploadée</returns>
        private static async Task<string> UploadImage(string imagePath, string albumName)
        {
            try
            {
                // Vérifier que le fichier existe
                if (!File.Exists(imagePath))
                {
                    throw new FileNotFoundException("Le fichier image n'existe pas", imagePath);
                }

                // Lire l'image et la convertir en Base64
                byte[] imageBytes = File.ReadAllBytes(imagePath);
                string base64Image = Convert.ToBase64String(imageBytes);

                using (var client = new HttpClient())
                {
                    // Préparer les données du formulaire
                    var content = new MultipartFormDataContent();
                    content.Add(new StringContent(API_KEY), "key");
                    content.Add(new StringContent(base64Image), "image");

                    // Ajouter l'album si spécifié
                    if (!string.IsNullOrEmpty(albumName))
                    {
                        content.Add(new StringContent(albumName), "album");
                    }

                    // Envoyer la requête
                    var response = await client.PostAsync(API_URL, content);
                    string result = await response.Content.ReadAsStringAsync();

                    // Parser la réponse JSON
                    JObject json = JObject.Parse(result);

                    if (json["success"].Value<bool>())
                    {
                        // Retourner l'URL de l'image
                        return json["data"]["url"].ToString();
                    }
                    else
                    {
                        string errorMessage = json["error"]["message"]?.ToString() ?? "Erreur inconnue";
                        throw new Exception($"Erreur ImgBB: {errorMessage}");
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("Erreur de connexion à ImgBB. Vérifiez votre connexion internet.", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de l'upload de l'image: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Upload une image depuis un tableau de bytes
        /// </summary>
        /// <param name="imageBytes">Données de l'image</param>
        /// <param name="fileName">Nom du fichier</param>
        /// <param name="albumName">Nom de l'album</param>
        /// <returns>URL de l'image uploadée</returns>
        public static async Task<string> UploadImageFromBytes(byte[] imageBytes, string fileName, string albumName = "")
        {
            try
            {
                string base64Image = Convert.ToBase64String(imageBytes);

                using (var client = new HttpClient())
                {
                    var content = new MultipartFormDataContent();
                    content.Add(new StringContent(API_KEY), "key");
                    content.Add(new StringContent(base64Image), "image");
                    content.Add(new StringContent(fileName), "name");

                    if (!string.IsNullOrEmpty(albumName))
                    {
                        content.Add(new StringContent(albumName), "album");
                    }

                    var response = await client.PostAsync(API_URL, content);
                    string result = await response.Content.ReadAsStringAsync();

                    JObject json = JObject.Parse(result);

                    if (json["success"].Value<bool>())
                    {
                        return json["data"]["url"].ToString();
                    }
                    else
                    {
                        throw new Exception("Erreur lors de l'upload");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur: {ex.Message}", ex);
            }
        }
    }
}