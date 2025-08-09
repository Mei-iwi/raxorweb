using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace razorweb.models
{
    //[Table("Posts")]
    public class Article
    {
        [Key]
        public int id { get; set; }
        [Required(ErrorMessage ="{0} Phai nhap")]
        [StringLength(255,MinimumLength = 5,ErrorMessage ="{0} phai dai tu {1} toi {2}")]
        [Column(TypeName = "nvarchar")]
        [DisplayName("Tieu de")]
        public string Title { get; set; }
        [DataType(DataType.Date)]
        [Required(ErrorMessage ="{0} Phai nhap")]
        [DisplayName("Ngay tao")]
        public DateTime Created { get; set; }
        [Column(TypeName = "ntext")]
        [DisplayName("Noi dung")]
        public string Content { get; set; }


    }
}