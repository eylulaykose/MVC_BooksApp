using System.ComponentModel.DataAnnotations;
using CORE.APP.Domain;

namespace Users.APP.Domain;

public class Role: Entity
{
    [Required, StringLength(25)]
    public string Name { get; set; }



    // for users-roles many to many relationship
    public List<UserRole> UserRoles { get; set; } = new List<UserRole>(); // navigation property for retrieving related UserRole

}