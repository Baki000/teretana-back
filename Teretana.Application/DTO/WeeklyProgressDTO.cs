using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teretana.Application.DTO
{
    public class WeeklyProgressDto
    {

        public int WeekNumber { get; set; }


        public int TotalDuration { get; set; }


        public int WorkoutCount { get; set; }


        public double AverageDifficulty { get; set; }


        public double AverageFatigue { get; set; }

    }
}
