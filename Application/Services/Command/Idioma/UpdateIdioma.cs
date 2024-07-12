using MediatR;

namespace EduServer_Plataform.Application.Services.Command.Idioma
{
    public class UpdateIdioma : IRequest<int>
    {
        public Guid IdIdioma { get; set; }
        public string? Nombre { get; set; }
<<<<<<< HEAD
        public string? Sigla { get; set; }
=======
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
    }
}
