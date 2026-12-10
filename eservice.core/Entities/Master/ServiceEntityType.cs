using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using core.Entities.Setting;
using Core.Entities;

namespace core.Entities.Master
{
    [Table("ServiceEntityType", Schema = "Master")]
    public class ServiceEntityType : TransactionEntityBase
    {
        [Required]
        public int FkServiceId { get; set; }

        [Required]
        public int FkEntityTypeId { get; set; }

        [ForeignKey(nameof(FkServiceId))]
        public Service? Service { get; set; }

        [ForeignKey(nameof(FkEntityTypeId))]
        public EntityType? EntityType { get; set; }
    }
}
