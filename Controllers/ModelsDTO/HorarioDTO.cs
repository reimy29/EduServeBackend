namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class HorarioDTO
    {
        public Guid IdHorario { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public string NroAula { get; set; }
        public Guid IdGrupo { get; set; }
        public Guid IdDia { get; set; }
    }
}
