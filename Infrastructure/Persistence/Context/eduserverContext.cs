using EduServer_Plataform.Domain.Models;
using EduServer_Plataform.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EduServer_Plataform.Converts;

namespace EduServer_Plataform.Infrastructure.Persistence
{
    public partial class eduserverContext : IdentityDbContext<UserValidate>
    {    
        public eduserverContext(DbContextOptions<eduserverContext> options)
            : base(options)
        {
        }
        public virtual DbSet<Registro> Registro { get; set; }
        public virtual DbSet<Docente> Docente { get; set; }
        public virtual DbSet<DocenteIdioma> DocenteIdioma { get; set; }
        public virtual DbSet<Estudiante> Estudiante { get; set; }
        public virtual DbSet<Grupo> Grupo { get; set; }
        public virtual DbSet<Idioma> Idioma { get; set; }
        public virtual DbSet<Modulo> Modulo { get; set; }
        public virtual DbSet<Persona> Persona { get; set; }
        public virtual DbSet<Programa> Programa { get; set; }
        public virtual DbSet<ProgramaIdioma> ProgramaIdioma { get; set; }
        public virtual DbSet<EleccionIdioma> EleccionIdioma { get; set; }
        public virtual DbSet<Inscripcion> Inscripcion { get; set; }
        public virtual DbSet<Nivel> Nivel { get; set; }
        public virtual DbSet<Unidad> Unidad { get; set; }
        public virtual DbSet<Pais> Pais { get; set; }
        public virtual DbSet<Departamento> Departamento { get; set; }
        public virtual DbSet<Provincia> Provincia { get; set; }
        public virtual DbSet<CursoExtra> CursoExtra { get; set; }
        public virtual DbSet<Horario> Horario { get; set; }
        public virtual DbSet<HorarioGrupo> HorarioGrupo { get; set; }
        public virtual DbSet<Dia> Dia { get; set; }
        public virtual DbSet<CursoExtraPrograma> CursoExtraPrograma { get; set; }
        public virtual DbSet<Turno> Turno { get; set; }
        public virtual DbSet<Modalidad> Modalidad { get; set; }
        public virtual DbSet<TipoAdmision> TipoAdmision { get; set; } 
        public virtual DbSet<Asistencia> Asistencia { get; set; }
        public virtual DbSet<TipoAsistencia> TipoAsistencia { get; set; }

        public virtual DbSet<Notificacion> Notificacion { get; set; }
        public DbSet<NotificacionLeidaRespaldo> NotificacionesLeidasRespaldo { get; set; }



        public virtual DbSet<PlazoNotas> PlazoNotas { get; set; }
      

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var timeOnlyConverter = new TimeOnlyConverter(); // Instancia del conversor
            //IDENTITY    
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Registro>(entity =>
            {
                entity.HasKey(e => e.IdRegistro);

                entity.ToTable("registro");

                entity.Property(e => e.IdRegistro)
                    .HasColumnName("idregistro");

                entity.Property(e => e.FechaRegistro)
                    .IsRequired()
                    .HasColumnName("fecharegistro");

                entity.Property(e => e.FechaReprobado)
                    .HasColumnName("fechareprobado");

                entity.Property(e => e.FechaCongelado)
                    .HasColumnName("fechacongelado");

                entity.Property(e => e.Estado)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasDefaultValue(RegistroEstado.Progreso)
                    .HasColumnName("estado")
                    .HasConversion(
                    v => v.ToString(),
                    v => (RegistroEstado)Enum.Parse(typeof(RegistroEstado), v));

                // Nueva configuración para Congelado (TipoCongelacion)
                entity.Property(e => e.TipoCongelacion)
                    .IsRequired(false)
                    .HasMaxLength(20)
                    .HasColumnName("tipoCongelacion") // Nombre de columna en la base de datos
                    .HasConversion(
                        v => v.HasValue ? v.ToString() : null,
                        v => !string.IsNullOrEmpty(v)
                            ? (TipoCongelacion?)Enum.Parse(typeof(TipoCongelacion), v)
                            : null);

                entity.Property(e => e.EstaCongelado)
                    .IsRequired()
                    .HasDefaultValue(false)
                    .HasColumnName("estacongelado");

                entity.Property(e => e.NotaFinal)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("notafinal");

                //BLOQUE 1 DE NOTA DE 50%

                entity.Property(e => e.ParticipacionBloque1)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("participacionbloque1");

                entity.Property(e => e.WritingBloque1)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("writingbloque1");

                entity.Property(e => e.SpeakingBloque1)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("speakingbloque1");

                entity.Property(e => e.TareasBloque1)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("tareasbloque1");

                entity.Property(e => e.ExamenBloque1)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("examenbloque1");

                entity.Property(e => e.PromedioBloque1)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("promediobloque1");

                //BLOQUE 2 DE NOTA DE 50%

                entity.Property(e => e.ParticipacionBloque2)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("participacionbloque2");

                entity.Property(e => e.WritingBloque2)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("writingbloque2");

                entity.Property(e => e.SpeakingBloque2)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("speakingbloque2");

                entity.Property(e => e.TareasBloque2)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("tareasbloque2");

                entity.Property(e => e.ExamenBloque2)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("examenbloque2");

                entity.Property(e => e.PromedioBloque2)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("promediobloque2");

                entity.Property(e => e.PuntosExtras)
                    .IsRequired(false)
                    .HasDefaultValue(null)
                    .HasColumnName("puntosextras");

                entity.Property(e => e.TotalPrecio)
                    .IsRequired()
                    .HasColumnName("totalprecio");

                entity.Property(e => e.IdGrupo)
                    .HasColumnName("idgrupo");

                entity.Property(e => e.IdEstudiante)
                    .HasColumnName("idEstudiante");

                entity.HasOne(d => d.IdGrupoNavigation)
                    .WithMany(p => p.Registro)
                    .HasForeignKey(d => d.IdGrupo)
                    .HasConstraintName("FK_registro_grupo");

                entity.HasOne(d => d.IdEstudianteNavigation)
                    .WithMany(p => p.Registro)
                    .HasForeignKey(d => d.IdEstudiante)
                    .OnDelete(DeleteBehavior.NoAction)
                    .HasConstraintName("FK_registro_estudiante");
            });

            modelBuilder.Entity<PlazoNotas>(entity =>
            {
                entity.ToTable("plazonotas");

                entity.HasKey(e => e.IdPlazoNotas)
                    .HasName("PK_plazoNotas");

                entity.Property(e => e.IdPlazoNotas)
                    .HasColumnName("idPlazoNotas");

                entity.Property(e => e.IdGrupo)
                    .HasColumnName("idgrupo");

                entity.Property(e => e.IdDocente)
                    .HasColumnName("idDocente");

                // Relación con Grupo (Uno a Muchos)
                entity.HasOne(p => p.IdGrupoNavigation)
                    .WithMany(g => g.PlazoNotas)
                    .HasForeignKey(p => p.IdGrupo)
                    .OnDelete(DeleteBehavior.NoAction);

                // Relación con Docente (Uno a Muchos, pero opcional)
                entity.HasOne(p => p.IdDocenteNavigation)
                    .WithMany(d => d.PlazoNotas)
                    .HasForeignKey(p => p.IdDocente)
                    .OnDelete(DeleteBehavior.SetNull); // Si el docente es eliminado, el plazo no desaparece

            });

            modelBuilder.Entity<TipoAdmision>(entity =>
            {
                entity.ToTable("tipoAdmision");

                entity.HasKey(e => e.IdTipoAdmision)
                    .HasName("PK_tipoAdmision");

                entity.Property(e => e.IdTipoAdmision)
                    .HasColumnName("idTipoAdmision");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(40)
                    .HasColumnName("nombre");

                entity.HasMany(os => os.Estudiante)
                    .WithOne(e => e.IdTipoAdmisionNavigation)
                    .HasForeignKey(e => e.IdTipoAdmision)
                    .HasConstraintName("FK_estudiante_tipoAdmision");
            });

            modelBuilder.Entity<Asistencia>(entity =>
            {
                entity.ToTable("asistencia");

                entity.HasKey(e => e.IdAsistencia)
                    .HasName("PK_Asistencia");

                entity.Property(e => e.IdAsistencia)
                    .HasColumnName("idAsistencia");

                entity.Property(e => e.FechaAsistencia)
                    .IsRequired()
                    .HasColumnName("fechaasistencia");

                entity.Property(e => e.IdTipoAsistencia)
                    .HasColumnName("idtipoasistencia");

                entity.Property(e => e.IdRegistro)
                    .HasColumnName("idregistro");

                entity.HasOne(d => d.IdTipoAsistenciaNavigation)
                    .WithMany()
                    .HasForeignKey(d => d.IdTipoAsistencia)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Asistencia_TipoAsistencia");

                // Relación con Registro
                entity.HasOne(d => d.IdRegistroNavigation)
                    .WithMany(p => p.Asistencia) // Si "Registro" tiene una colección "Asistencias"
                    .HasForeignKey(d => d.IdRegistro)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_Asistencia_Registro");
            });

            modelBuilder.Entity<TipoAsistencia>(entity =>
            {
                entity.ToTable("tipoAsistencia");

                entity.HasKey(e => e.IdTipoAsistencia)
                    .HasName("PK_tipoAsistencia");

                entity.Property(e => e.IdTipoAsistencia)
                    .HasColumnName("idTipoAsistencia");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(40)
                    .HasColumnName("nombre");

                entity.Property(e => e.Sigla)
                    .IsRequired()
                    .HasMaxLength(10)
                    .HasColumnName("sigla");
            });

            modelBuilder.Entity<Nivel>(entity =>
            {
                entity.HasKey(n => n.IdNivel);

                entity.ToTable("nivel");

                entity.Property(n => n.IdNivel)
                    .HasColumnName("idNivel");

                entity.Property(n => n.Nombre)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("nombre");

                entity.Property(n => n.Sigla)
                    .IsRequired()
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("sigla");

                entity.HasMany(n => n.Modulo)
                    .WithOne(m => m.IdNivelNavigation)
                    .HasForeignKey(m => m.IdNivel)
                    .HasConstraintName("FK_nivel_modulo");
            });

            modelBuilder.Entity<Dia>(entity =>
            {
                entity.HasKey(h => h.IdDia);

                entity.ToTable("dia");

                entity.HasIndex(h => h.IdDia, "IX_dia_idDia");

                entity.Property(h => h.IdDia)
                    .HasColumnName("idDia");

                entity.Property(h => h.Nombre)
                    .IsRequired()
                    .HasColumnName("nombre");

                entity.HasMany(d => d.Horario)
                    .WithOne(h => h.IdDiaNavigation)
                    .HasForeignKey(h => h.IdDia)
                    .HasConstraintName("FK_dia_horario");
            });

            modelBuilder.Entity<Modalidad>(entity =>
            {
                entity.HasKey(e => e.IdModalidad)
                    .HasName("PK_modalidad");

                entity.ToTable("modalidad");

                entity.Property(e => e.IdModalidad)
                    .HasColumnName("idModalidad");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("nombre");

                entity.HasMany(e => e.Grupo)
                    .WithOne(g => g.IdModalidadNavigation)
                    .HasForeignKey(g => g.IdModalidad)
                    .HasConstraintName("FK_modalidad_grupo");
            });

            modelBuilder.Entity<Turno>(entity =>
            {
                entity.HasKey(t => t.IdTurno);

                entity.ToTable("turno");

                entity.Property(t => t.IdTurno)
                    .HasColumnName("idTurno");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("nombre");

                entity.HasMany(e => e.Grupo)
                    .WithOne(g => g.IdTurnoNavigation)
                    .HasForeignKey(g => g.IdTurno)
                    .HasConstraintName("FK_turno_grupo");
            });

            modelBuilder.Entity<Horario>(entity =>
            {
                entity.HasKey(e => e.IdHorario)
                    .HasName("PK_horario");

                entity.ToTable("horario");

                entity.Property(e => e.IdHorario).HasColumnName("idHorario");
                entity.Property(e => e.HoraInicio)
                    .IsRequired()
                    .HasColumnName("horaInicio");

                entity.Property(e => e.HoraFin)
                    .IsRequired()
                    .HasColumnName("horaFin");

                entity.Property(e => e.IdDia)
                    .HasColumnName("idDia");

                entity.HasMany(e => e.HorarioGrupo)
                    .WithOne(hg => hg.IdHorarioNavigation)
                    .HasForeignKey(hg => hg.IdHorario)
                    .HasConstraintName("FK_horarioGrupo_horario");

                entity.HasOne(h => h.IdDiaNavigation)
                    .WithMany(d => d.Horario)
                    .HasForeignKey(h => h.IdDia)
                    .HasConstraintName("FK_horario_dia");
            });

            modelBuilder.Entity<HorarioGrupo>(entity =>
            {
                entity.HasKey(e => e.IdHorarioGrupo)
                    .HasName("PK_horarioGrupo");

                entity.ToTable("horarioGrupo");

                entity.Property(e => e.IdHorarioGrupo).HasColumnName("idHorarioGrupo");
                entity.Property(e => e.NroAula).HasColumnName("nroAula").IsRequired(false);
                entity.Property(e => e.IdHorario).HasColumnName("idHorario");
                entity.Property(e => e.IdGrupo).HasColumnName("idGrupo");

                entity.HasOne(e => e.IdHorarioNavigation)
                    .WithMany(h => h.HorarioGrupo)
                    .HasForeignKey(e => e.IdHorario)
                    .HasConstraintName("FK_horarioGrupo_horario");

                entity.HasOne(e => e.IdGrupoNavigation)
                    .WithMany(g => g.HorarioGrupo)
                    .HasForeignKey(e => e.IdGrupo)
                    .HasConstraintName("FK_horarioGrupo_grupo");
            });

            modelBuilder.Entity<CursoExtraPrograma>(entity =>
            {
                entity.HasKey(e => e.IdCursoExtraPrograma);

                entity.ToTable("cursoextraprograma");

                entity.Property(e => e.IdCursoExtraPrograma)
                    .HasColumnName("idcursoextraprograma");

                entity.Property(e => e.IdCursoExtra)
                    .HasColumnName("idcursoextra");

                entity.Property(e => e.IdPrograma)
                    .HasColumnName("idprograma");

                entity.HasOne(cep => cep.IdCursoExtraNavigation)
                    .WithMany(ce => ce.CursoExtraPrograma)
                    .HasForeignKey(cep => cep.IdCursoExtra)
                    .HasConstraintName("FK_cursoextraprograma_cursoextra");

                entity.HasOne(cep => cep.IdProgramaNavigation)
                    .WithMany(p => p.CursoExtraPrograma)
                    .HasForeignKey(cep => cep.IdPrograma)
                    .HasConstraintName("FK_cursoextraprograma_programa");
            });

            modelBuilder.Entity<CursoExtra>(entity =>
            {
                entity.HasKey(e => e.IdCursoExtra);

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("nombre");

                entity.HasMany(d => d.Inscripcion)
                    .WithOne(p => p.IdCursoExtraNavigation)
                    .HasForeignKey(d => d.IdCursoExtra)
                    .HasConstraintName("FK_cursoextra_inscripcion")
                    .IsRequired(false);
            });

            modelBuilder.Entity<Pais>(entity =>
            {
                entity.HasKey(e => e.IdPais)
                     .HasName("PK_pais");

                entity.ToTable("pais");

                entity.Property(e => e.IdPais)
                    .HasColumnName("idpais");

                entity.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nombre");

                entity.HasMany(p => p.Departamento)
                    .WithOne(d => d.IdPaisNavigation)
                    .HasForeignKey(d => d.IdPais)
                    .HasConstraintName("FK_departamento_pais");
            });

            modelBuilder.Entity<Departamento>(entity =>
            {
                entity.HasKey(e => e.IdDepartamento)
                    .HasName("PK_departamento");

                entity.ToTable("departamento");

                entity.Property(e => e.IdDepartamento)
                    .HasColumnName("idDepartamento");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("nombre");

                entity.Property(e => e.IdPais)
                    .HasColumnName("idpais");

                entity.HasOne(d => d.IdPaisNavigation)
                   .WithMany(p => p.Departamento)
                   .HasForeignKey(d => d.IdPais)
                   .HasConstraintName("FK_departamento_pais");
            });

            modelBuilder.Entity<Provincia>(entity =>
            {
                entity.HasKey(e => e.IdProvincia)
                    .HasName("PK_provincia");

                entity.ToTable("provincia");

                entity.Property(e => e.IdProvincia)
                    .HasColumnName("idProvincia");

                entity.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nombre");

                entity.Property(e => e.IdDepartamento)
                    .HasColumnName("idDepartamento");

                entity.HasOne(p => p.IdDepartamentoNavigation)
                    .WithMany(d => d.Provincia)
                    .HasForeignKey(p => p.IdDepartamento).IsRequired()
                    .HasConstraintName("FK_provincia_departamento");
            });

            modelBuilder.Entity<Unidad>(entity =>
            {
                entity.HasKey(e => e.IdUnidad)
                     .HasName("PK_unidad");

                entity.ToTable("unidad");

                entity.Property(e => e.IdUnidad)
                   .HasColumnName("idunidad");

                entity.Property(e => e.NroUnidad)
                   .IsRequired()
                   .HasColumnName("nrounidad");

                entity.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsRequired(false)
                    .HasColumnName("nombre");

                entity.Property(e => e.Descripcion)
                    .HasMaxLength(500)
                    .IsRequired(false)
                    .HasColumnName("descripcion");

                entity.Property(e => e.Documento)
                    .HasColumnName("documento")
                    .HasColumnType("varbinary(max)");

                entity.Property(e => e.NombreDocumento)
                    .HasMaxLength(100)
                    .IsRequired(false)
                    .HasColumnName("nombredocumento");

                entity.Property(e => e.IdModulo)
                   .HasColumnName("idmodulo");

                entity.HasOne(d => d.IdModuloNavigation)
                    .WithMany(p => p.Unidad)
                    .HasForeignKey(d => d.IdModulo)
                    .HasConstraintName("FK_unidad_modulo");
            });

            modelBuilder.Entity<Docente>(entity =>
            {
                entity.HasKey(e => e.IdDocente);

                entity.ToTable("docente");

                entity.HasIndex(e => e.IdPersona, "IX_docente_idPersona");

                entity.Property(e => e.IdDocente)
                    .HasColumnName("idDocente");

                entity.Property(e => e.IdPersona)
                    .HasColumnName("idPersona");

                entity.Property(e => e.Cv)
                    .HasColumnName("cv")
                    .HasColumnType("varbinary(max)");

                entity.HasOne(d => d.IdPersonaNavigation)
                    .WithMany(p => p.Docente)
                    .HasForeignKey(d => d.IdPersona)
                    .HasConstraintName("FK_docente_persona");
            });

            modelBuilder.Entity<DocenteIdioma>(entity =>
            {
                entity.HasKey(e => e.IdDocenteIdioma)
                    .HasName("PK_docenteIdioma");

                entity.ToTable("docenteIdioma");

                entity.Property(e => e.IdDocenteIdioma)
                    .ValueGeneratedNever()
                    .HasColumnName("idDocenteIdioma");

                entity.Property(e => e.IdDocente)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("idDocente");

                entity.Property(e => e.IdIdioma)
                .HasColumnName("idIdioma");

                entity.HasOne(d => d.IdIdiomaNavigation)
                    .WithMany(p => p.DocenteIdioma)
                    .HasForeignKey(d => d.IdIdioma)
                    .HasConstraintName("FK_docenteIdioma_idioma");

                entity.HasOne(d => d.IdDocenteNavigation)
                    .WithMany(p => p.DocenteIdioma)
                    .HasForeignKey(d => d.IdDocente)
                    .HasConstraintName("FK_docenteIdioma_docente");
            });

            modelBuilder.Entity<Estudiante>(entity =>
            {
                entity.HasKey(e => e.IdEstudiante);

                entity.ToTable("estudiante");

                entity.HasIndex(e => e.IdPersona, "IX_estudiante_idPersona");

                entity.Property(e => e.IdEstudiante)
                    .IsUnicode(false)
                    .HasColumnName("idEstudiante");

                entity.Property(e => e.IdPersona).HasColumnName("idPersona").IsRequired();

                entity.Property(e => e.OrganizacionSocial)
                .HasColumnName("OrganizacionSocial")
                .IsRequired(false);

                entity.Property(e => e.Credito)
                .HasColumnName("credito")
                .IsRequired(false);

                entity.Property(e => e.IdTipoAdmision).HasColumnName("IdTipoAdmision").IsRequired();

                entity.HasOne(d => d.IdPersonaNavigation)
                    .WithMany(p => p.Estudiante)
                    .HasForeignKey(d => d.IdPersona)
                    .HasConstraintName("FK_estudiante_persona");

                entity.HasOne(e => e.IdInscripcionNavigation)
                    .WithOne(i => i.IdEstudianteNavigation)
                    .HasForeignKey<Inscripcion>(i => i.IdEstudiante)
                    .HasConstraintName("FK_estudiante_inscripcion");

                entity.HasOne(e => e.IdTipoAdmisionNavigation)
                    .WithMany(os => os.Estudiante)
                    .HasForeignKey(e => e.IdTipoAdmision)
                    .HasConstraintName("FK_Estudiante_IdTipoAdmision");

                entity.HasMany(e => e.Registro)
                    .WithOne(r => r.IdEstudianteNavigation)
                    .HasForeignKey(r => r.IdEstudiante)
                    .HasConstraintName("FK_registro_estudiante");
            });

            modelBuilder.Entity<Inscripcion>(entity =>
            {
                entity.HasKey(e => e.IdInscripcion);

                entity.ToTable("inscripcion");

                entity.Property(e => e.IdInscripcion).HasColumnName("idInscripcion").IsRequired();
                entity.Property(e => e.IdPrograma).HasColumnName("idPrograma").IsRequired(false);
                entity.Property(e => e.IdEstudiante).HasColumnName("idEstudiante").IsRequired();
                entity.Property(e => e.IdCursoExtra).HasColumnName("idCursoExtra").IsRequired(false);

                entity.Property(e => e.Descripcion)
                    .HasMaxLength(255)
                    .IsRequired(false)
                    .HasColumnName("descripcion");

                entity.HasOne(i => i.IdCursoExtraNavigation)
                    .WithMany(c => c.Inscripcion)
                    .HasForeignKey(i => i.IdCursoExtra)
                    .IsRequired(false)
                    .HasConstraintName("FK_inscripcion_cursoExtra");

                entity.HasOne(i => i.IdEstudianteNavigation)
                    .WithOne(e => e.IdInscripcionNavigation)
                    .HasForeignKey<Inscripcion>(i => i.IdEstudiante)
                    .HasConstraintName("FK_inscripcion_estudiante");

                entity.HasOne(i => i.IdProgramaNavigation)
                    .WithMany(p => p.Inscripcion)
                    .HasForeignKey(i => i.IdPrograma)
                    .IsRequired(false)
                    .HasConstraintName("FK_inscripcion_programa");
            });

            modelBuilder.Entity<EleccionIdioma>(entity =>
            {
                entity.HasKey(e => e.IdEleccionIdioma);

                entity.ToTable("eleccionIdioma");

                entity.Property(e => e.IdEleccionIdioma).HasColumnName("idEleccionIdioma");
                entity.Property(e => e.IdIdioma).HasColumnName("idIdioma");
                entity.Property(e => e.IdInscripcion).HasColumnName("idInscripcion");
                entity.Property(e => e.IdModulo).HasColumnName("idModulo");

                entity.HasOne(e => e.IdIdiomaNavigation)
                    .WithMany(i => i.EleccionIdioma)
                    .HasForeignKey(e => e.IdIdioma)
                    .HasConstraintName("FK_eleccionIdioma_idioma");

                entity.HasOne(e => e.IdInscripcionNavigation)
                    .WithMany(i => i.EleccionIdioma)
                    .HasForeignKey(e => e.IdInscripcion)
                    .HasConstraintName("FK_eleccionIdioma_inscripcion");

                entity.HasOne(e => e.IdModuloNavigation)
                   .WithMany(m => m.EleccionIdioma)
                   .HasForeignKey(e => e.IdModulo)
                   .HasConstraintName("FK_eleccionIdioma_modulo");
            });

            modelBuilder.Entity<Programa>(entity =>
            {
                entity.HasKey(e => e.IdPrograma);

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("nombre");

                entity.Property(e => e.Duracion)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("duracion");

                entity.Property(e => e.TotalPrecio)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasColumnName("totalprecio");

                entity.HasMany(d => d.Inscripcion)
                    .WithOne(p => p.IdProgramaNavigation)
                    .HasForeignKey(d => d.IdPrograma)
                    .HasConstraintName("FK_programa_inscripcion")
                    .IsRequired(false);
            });

            modelBuilder.Entity<ProgramaIdioma>(entity =>
            {
                entity.HasKey(e => e.IdProgramaIdioma);

                entity.ToTable("programaidioma");

                entity.Property(e => e.IdProgramaIdioma)
                    .HasColumnName("idprogramaidioma");

                entity.Property(e => e.IdPrograma)
                    .HasColumnName("idprograma");

                entity.Property(e => e.IdIdioma)
                    .HasColumnName("ididioma");

                entity.HasOne(pi => pi.IdProgramaNavigation)
                    .WithMany(p => p.ProgramaIdioma)
                    .HasForeignKey(pi => pi.IdPrograma)
                    .HasConstraintName("FK_programaidioma_programa");

                entity.HasOne(pi => pi.IdIdiomaNavigation)
                    .WithMany(i => i.ProgramaIdioma)
                    .HasForeignKey(pi => pi.IdIdioma)
                    .HasConstraintName("FK_programaidioma_idioma");

                entity.HasIndex(pi => new { pi.IdPrograma, pi.IdIdioma })
                    .IsUnique()
                    .HasDatabaseName("IX_ProgramaIdioma_IdPrograma_IdIdioma");
            });

            modelBuilder.Entity<Grupo>(entity =>
            {
                entity.HasKey(e => e.IdGrupo)
                    .HasName("PK_grupo");

                entity.ToTable("grupo");

                entity.Property(e => e.IdGrupo)
                    .HasColumnName("idGrupo");

                entity.Property(e => e.Nombre)
                    .HasMaxLength(50)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("nombre");

                entity.Property(e => e.NombreAntGrupo)
                    .HasMaxLength(100)
                    .IsRequired(false)
                    .IsUnicode(false)
                    .HasColumnName("nombreAntGrupo");

                entity.Property(e => e.Cupos).HasColumnName("cupos").IsRequired();

                entity.Property(e => e.CuentaZoom)
                    .HasMaxLength(100)
                    .IsRequired(false)
                    .IsUnicode(false)
                    .HasColumnName("cuentaZoom");

                entity.Property(e => e.ContrasenaZoom)
                    .HasMaxLength(100)
                    .IsRequired(false)
                    .IsUnicode(false)
                    .HasColumnName("contrasenaZoom");

                entity.Property(e => e.NombreAuxiliar)
                    .IsRequired(false)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nombreAuxiliar");

                entity.Property(e => e.CelularAuxiliar)
                    .IsRequired(false)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("celularAuxiliar");

                entity.Property(e => e.FechaInicio)
                    .IsRequired()
                    .HasColumnName("fechainicio");

                entity.Property(e => e.FechaFin)
                    .IsRequired()
                    .HasColumnName("fechafin");

                entity.Property(e => e.IdTurno).HasColumnName("idTurno");
                entity.Property(e => e.IdDocente).HasColumnName("idDocente");
                entity.Property(e => e.IdModulo).HasColumnName("idModulo");
                entity.Property(e => e.IdModalidad).HasColumnName("idModalidad");

                entity.HasMany(e => e.HorarioGrupo)
                    .WithOne(hg => hg.IdGrupoNavigation)
                    .HasForeignKey(hg => hg.IdGrupo)
                    .HasConstraintName("FK_horarioGrupo_Grupo");

                entity.HasOne(e => e.IdTurnoNavigation)
                    .WithMany(t => t.Grupo)
                    .HasForeignKey(e => e.IdTurno)
                    .HasConstraintName("FK_grupo_Turno");

                entity.HasOne(e => e.IdModalidadNavigation)
                    .WithMany(m => m.Grupo)
                    .HasForeignKey(e => e.IdModalidad)
                    .HasConstraintName("FK_grupo_Modalidad");

                entity.HasMany(g => g.Registro)
                    .WithOne(r => r.IdGrupoNavigation)
                    .HasForeignKey(r => r.IdGrupo)
                    .HasConstraintName("FK_registro_Grupo");

                entity.HasOne(d => d.IdDocenteNavigation)
                    .WithMany(p => p.Grupo)
                    .HasForeignKey(d => d.IdDocente)
                    .HasConstraintName("FK_grupo_docente");

                entity.HasOne(d => d.IdModuloNavigation)
                    .WithMany(p => p.Grupo)
                    .HasForeignKey(d => d.IdModulo)
                    .HasConstraintName("FK_grupo_modulo")
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Idioma>(entity =>
            {
                entity.HasKey(e => e.IdIdioma)
                        .HasName("PK_idioma");

                entity.ToTable("idioma");
                entity.HasIndex(e => e.IdIdioma, "IX_idioma_idIdioma");

                entity.Property(e => e.IdIdioma)
                        .HasColumnName("idIdioma");

                entity.Property(e => e.Sigla)
                        .HasMaxLength(15)
                        .IsUnicode(false)
                        .HasColumnName("sigla");

                entity.Property(e => e.Nombre)
                        .IsRequired()
                        .HasMaxLength(60)
                        .IsUnicode(false)
                        .HasColumnName("nombre");

                entity.HasMany(e => e.Modulo)
                        .WithOne(m => m.IdIdiomaNavigation)
                        .HasForeignKey(m => m.IdIdioma)
                        .HasConstraintName("FK_modulo_idioma");

                entity.HasMany(e => e.EleccionIdioma)
                        .WithOne(ei => ei.IdIdiomaNavigation)
                        .HasForeignKey(ei => ei.IdIdioma)
                        .HasConstraintName("FK_eleccionIdioma_idioma");
            });

            modelBuilder.Entity<Modulo>(entity =>
            {
                entity.HasKey(m => m.IdModulo);

                entity.ToTable("modulo");

                entity.Property(e => e.IdIdioma);

                entity.Property(e => e.IdModulo)
                        .HasColumnName("idModulo");

                entity.Property(e => e.Nombre)
                        .HasMaxLength(30)
                        .IsUnicode(false)
                        .IsRequired()
                        .HasColumnName("nombre");

                entity.Property(e => e.Sigla)
                        .HasMaxLength(20)
                        .IsUnicode(false)
                        .HasColumnName("sigla");

                entity.Property(e => e.Estado)
                        .IsRequired()
                        .HasDefaultValue(ModuloEstado.Vigente)
                        .HasColumnName("estado")
                        .HasConversion(
                        v => v.ToString(),
                        v => (ModuloEstado)Enum.Parse(typeof(ModuloEstado), v));

                entity.Property(m => m.IdIdioma)
                       .HasColumnName("idIdioma");

                entity.Property(m => m.IdNivel)
                        .HasColumnName("idNivel");

                entity.HasOne(d => d.IdIdiomaNavigation)
                        .WithMany(p => p.Modulo)
                        .HasForeignKey(d => d.IdIdioma)
                        .OnDelete(DeleteBehavior.NoAction)
                        .HasConstraintName("FK_modulo_mdioma");

                entity.HasOne(d => d.IdNivelNavigation)
                        .WithMany(p => p.Modulo)
                        .HasForeignKey(d => d.IdNivel)
                        .OnDelete(DeleteBehavior.NoAction)
                        .HasConstraintName("FK_modulo_nivel");

                entity.HasMany(m => m.EleccionIdioma)
                        .WithOne(e => e.IdModuloNavigation)
                        .HasForeignKey(e => e.IdModulo)
                        .HasConstraintName("FK_modulo_eleccionIdioma");
            });
            modelBuilder.Entity<NotificacionLeidaRespaldo>(entity =>
            {
                entity.Property(e => e.Observacion)
                    .HasMaxLength(500)
                    .IsRequired(false);
            });

            modelBuilder.Entity<Persona>(entity =>
            {
                entity.HasKey(e => e.IdPersona)
                    .HasName("PK_persona");

                entity.ToTable("persona");

                entity.HasIndex(e => e.Usuarioid, "IX_persona_usuarioid")
                    .IsUnique()
                    .HasFilter("([usuarioid] IS NOT NULL)");

                entity.Property(e => e.Ci)
                    .IsRequired(false)
                    .HasMaxLength(40)
                    .HasColumnName("ci");

                entity.Property(e => e.Correo)
                    .IsRequired(false)
                    .HasMaxLength(100)
                    .HasColumnName("correo");

                entity.Property(e => e.IdPersona)
                    .HasDefaultValueSql("(newid())")
                    .HasColumnName("idPersona");

                entity.Property(e => e.AnioAdmision)
                    .HasColumnType("date")
                    .IsRequired(false)
                    .HasColumnName("anioAdmision");

                entity.Property(e => e.Celular)
                    .IsRequired()
                    .HasColumnName("celular");

                entity.Property(e => e.IdDepartamento)
                    .IsRequired()
                    .IsUnicode(false)
                    .HasColumnName("idDepartamento");

                entity.Property(e => e.IdProvincia)
                    .IsRequired(false)
                    .IsUnicode(false)
                    .HasColumnName("idProvincia");

                entity.Property(e => e.FechaNacimiento)
                    .IsRequired(false)
                    .HasColumnType("date")
                    .HasColumnName("fechaNacimiento");

                entity.Property(e => e.Nombre)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("nombre");

                entity.Property(e => e.Apellido)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("apellido");

                entity.Property(e => e.Sexo)
                    .IsRequired()
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("sexo")
                    .HasConversion(
                        v => v.ToString(),
                        v => (PersonaSexo)Enum.Parse(typeof(PersonaSexo), v));

                entity.Property(e => e.CodigoRegion)
                    .HasMaxLength(30)
                    .IsUnicode(false)
                    .HasColumnName("codigoregion");

                entity.Property(e => e.Usuarioid)
                    .HasColumnName("usuarioid");

                entity.HasOne(d => d.IdUserNavigation)
                    .WithMany()
                    .HasForeignKey(d => d.Usuarioid)
                    .HasConstraintName("FK_persona_usuario")
                    .IsRequired(false);

                entity.HasOne(d => d.IdDepartamentoNavigation)
                    .WithMany(p => p.Persona)
                    .HasForeignKey(d => d.IdDepartamento)
                    .HasConstraintName("FK_persona_departamento");

                entity.HasOne(d => d.IdProvinciaNavigation)
                    .WithMany(p => p.Persona)
                    .HasForeignKey(d => d.IdProvincia)
                    .HasConstraintName("FK_persona_provincia");

                entity.Property(e => e.Imagen)
                    .HasColumnName("imagen")
                    .HasMaxLength(300) // puedes ajustar esto si usas URLs largas
                    .IsUnicode(false)
                    .IsRequired(false);

            });

            modelBuilder.HasSequence<int>("UserSecuenciaUnique").StartsAt(1);
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}