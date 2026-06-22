using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Teretana.Domain.Enums;

namespace Teretana.Application.DTO
{
    public class WorkoutDto
    {

        public int Id { get; set; }


        public ExerciseType ExerciseType { get; set; }


        public int Duration { get; set; }


        public int CaloriesBurned { get; set; }


        public int Difficulty { get; set; }


        public int Fatigue { get; set; }


        public string? Notes { get; set; }


        public DateTime WorkoutDate { get; set; }

    }
}
