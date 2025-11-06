namespace Practica6MVC.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);


        //public string tal Producto? producto -> acepta nulos


        //ErrorViewModelId BIEN ->Convencion

        //[ForeingKey(Tabla)]
        //public IdCliente

        //producto -> cliente y provedor


        //si no sigue convencion se debe de establcer la llave foranea
    }
}
