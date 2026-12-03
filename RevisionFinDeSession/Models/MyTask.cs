using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        [Key]
        public int Id { get; set; }

        [StringLength(64, MinimumLength = 4)]
        [DisplayName("Name")]
        public string Name { get; set; }

        [Length(10, 1024)]
        [DisplayName("Comments")]
        public string Comments { get; set; }

        public DateTime? CompletionDate { get; set; }

        [ValidateNever]
        [DisplayName("Project")]
        public Project Project { get; set; }

        [ForeignKey("Project")]
        public int ProjectId { get; set; }
    }
}
