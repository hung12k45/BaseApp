using BaseApp.Infrastructure.SharedKernel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseApp.Data.Entities
{
    [Table("Tags")]
    public class Tag : DomainEntity<string>
    {

        [MaxLength(50)]
        [Required]
        public required string Name { get; set; }

        [MaxLength(50)]
        [Required]
        public required string Type { get; set; }

    }
}
