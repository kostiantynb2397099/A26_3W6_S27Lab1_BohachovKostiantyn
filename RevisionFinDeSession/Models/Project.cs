using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace RevisionFinDeSession.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }
        
        [DisplayName("Name")]
        public string Name { get; set; }

        [ValidateNever]
        public List<MyTask> ListTaches { get; set; }
    }
}
