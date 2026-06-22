using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Teretana.Domain.Enums;
using Teretana.Domain.Models;

namespace Teretana.Domain.Models;


public class Workout
{

    public int Id { get; set; }


    public int UserId { get; set; }


    public User User { get; set; } = null!;
    public ExerciseType ExerciseType { get; set; }
    public int Duration { get; set; }
    public int CaloriesBurned { get; set; }
    public int Difficulty { get; set; }
    public int Fatigue { get; set; }

    public string? Notes { get; set; }
    public DateTime WorkoutDate { get; set; }
    public DateTime CreatedAt { get; set; }
        = DateTime.UtcNow;

}
