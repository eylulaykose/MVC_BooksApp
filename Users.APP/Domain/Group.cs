using System.ComponentModel.DataAnnotations;
using CORE.APP.Domain;

namespace Users.APP.Domain;

public class Group: Entity
{
    [Required]
    [StringLength(100)] 
    public string Title { get; set; }



    // for group-users one to many relationship
    public List<User> Users { get; set; } = new List<User>(); // navigation property for retrieving related User entities data
    // of the Group entity data in queries,

}