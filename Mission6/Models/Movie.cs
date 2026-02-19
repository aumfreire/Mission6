using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6.Models;

public class Movie
{
    [Key]
    public int MovieId { get; set; }
    
    
    [ForeignKey("CategoryId")]
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = string.Empty;

    
    [Required(ErrorMessage = "Year is required")]
    [Range(1888, int.MaxValue, ErrorMessage = "Year must be 1888 or later.")]
    public int Year { get; set; }


    
    public string? Director { get; set; } = string.Empty;

    
    public string? Rating { get; set; } = string.Empty;

    
    [Required(ErrorMessage = "Please choose whether it was edited.")]
    public bool? Edited { get; set; }
    
    public string? LentTo { get; set; }
    
    
    [Required(ErrorMessage = "Please choose whether it was copied to Plex.")]
    public bool? CopiedToPlex { get; set; }

    
    [StringLength(25)]
    public string? Notes { get; set; }
}