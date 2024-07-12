namespace EduServer_Plataform.Controllers.ModelsDTO
{
    public class HorarioDTO
    {
        public Guid IdHorario { get; set; }
<<<<<<< HEAD
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFin { get; set; }
=======
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public string NroAula { get; set; }
        public Guid IdGrupo { get; set; }
>>>>>>> 835cb38a53a346ed8332be393d5eea358efe7763
        public Guid IdDia { get; set; }
    }
}
