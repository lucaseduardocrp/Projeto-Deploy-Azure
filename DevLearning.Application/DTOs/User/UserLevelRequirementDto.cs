using System.ComponentModel.DataAnnotations.Schema;

namespace DevLearning.Application.DTOs.User
{
    public class UserLevelRequirementDto
    {
        public int Level { get; set; }

        [NotMapped]
        public int ExperienceRequired { get; set; }
    }
}
