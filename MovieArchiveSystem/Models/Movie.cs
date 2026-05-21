using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace MovieArchiveSystem.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Genre is required.")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Director is required.")]
        public string Director { get; set; } = string.Empty;

        [Range(1888, 2100, ErrorMessage = "Please enter a valid release year.")]
        public int ReleaseYear { get; set; }

        [Range(0, 10, ErrorMessage = "Rating must be between 0 and 10.")]
        public double Rating { get; set; }

        public string? PosterPath { get; set; }

        [NotMapped]
        public IFormFile? PosterFile { get; set; }
    }
}