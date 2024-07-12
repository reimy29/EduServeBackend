using EduServer_Plataform.Controllers.ModelsDTO;
using MediatR;

namespace EduServer_Plataform.Application.Services.Queries.Programa
{
<<<<<<<< HEAD:Application/Services/Queries/Programa/GetProgramaById.cs
    public class GetProgramaById : IRequest<ProgramaDTO>
========
    public class GetProgramaId : IRequest<ProgramaDTO>
>>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763:Application/Services/Queries/Programa/GetProgramaId.cs
    {
        public Guid IdPrograma { get; set; }
    }
}
