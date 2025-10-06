using System.ComponentModel.DataAnnotations;

namespace CustomConfiguration.Entity;

public class Configuration
{
    [Key]
    public required string Key { get; set; }
    public required string Value{ get; set; }
}