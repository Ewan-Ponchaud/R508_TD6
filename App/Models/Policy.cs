using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace App.Models
{

    [Table(("Policy"))]
    public partial class Policy
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("idPolicy")]
        public int IdPolicy { get; set; }

        [Column("policyName")]
        [MaxLength(10)]
        [Required]
        public string PolicyName { get; set; } = null!;


        [InverseProperty(nameof(Product.NavigationPolicy))]
        public virtual ICollection<Product> Products { get; set; } = null!;


    }
}
