
using System.ComponentModel.DataAnnotations;

namespace SCA.Domain.Entities;

public class DisponibilidadeProfessor
{
    public int Id { get; set; }

    public DayOfWeek DiaSemana { get; set; }

    public TimeOnly HoraInicio { get; set; }

    public TimeOnly HoraFim { get; set; }

    public int ProfessorId { get; set; }

    public Professor Professor { get; set; } = null!;

    public bool ContemHorario(
        DayOfWeek dia,
        TimeOnly inicio,
        TimeOnly fim)
    {
        return DiaSemana == dia &&
               HoraInicio <= inicio &&
               HoraFim >= fim &&
               inicio < fim;
    }
}