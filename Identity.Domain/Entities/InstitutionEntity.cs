using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Domain.Entities
{
    [Table("institution", Schema = Schemes.INSTITUTION)]
    public class InstitutionEntity : BaseEntity
    {
        [Column("name")]
        public required string Name { get; set; }  

        [Column("alias")]
        public required string Alias { get; set; }

        public List<UserEntity>? Users { get; set; }
    }
}
