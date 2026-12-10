using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

[Table("ProfileDefaultAction", Schema = "Lookup")]
public class ProfileDefaultAction
{
    public int Id { get; set; }
    public int FkDefaultActionId { get; set; }

    public int FkUserProfileId { get; set; }
}
