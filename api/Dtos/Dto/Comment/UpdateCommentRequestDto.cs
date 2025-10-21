using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Dto.Comment
{
    public class UpdateCommentRequestDto
    {
        [Required]
        [MinLength(5,ErrorMessage ="Content must be at least 10 characters long")]
        public string Content { get; set; } = string.Empty;
        [Required]
        [MinLength(5, ErrorMessage = "Content must be at least 10 characters long")]
        [MaxLength(20, ErrorMessage = "Title must be maximum 20 characters long")]
        public string Title { get; set; } = string.Empty;
    }
}