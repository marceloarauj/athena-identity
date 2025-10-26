using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Domain.Entities
{
    [Table("institution_design", Schema = Schemes.INSTITUTION)]
    public class InstitutionDesignEntity : BaseEntity
    {
        [Column("logo_url")]
        public string? LogoUrl { get; set; }

        [Column("primary_color")]
        public string? PrimaryColor { get; set; }

        [Column("secondary_color")]
        public string? SecondaryColor { get; set; }

        [Column("danger_color")]
        public string? DangerColor { get; set; }

        [Column("updated_by")]
        public Guid UpdatedBy { get; set; }

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("institution_id")]
        [ForeignKey("InstitutionEntity")]
        public Guid InstitutionId { get; set; }

        public InstitutionEntity? InstitutionEntity { get; set; }
    }
}