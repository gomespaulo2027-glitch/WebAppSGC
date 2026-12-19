using System.Collections.Generic;

namespace SCG.UI.Web.Models
{
    public class ClientesIndexViewModel
    {
        public string Pesquisa { get; set; }
        public IList<ClienteListItemViewModel> Clientes { get; set; }
    }

    public class ClienteListItemViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
    }

    public class ClienteDetailsViewModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
    }
}
