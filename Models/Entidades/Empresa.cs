using System.ComponentModel.DataAnnotations;

namespace WebAppIndustriaJFTDS_II_26_I.Models.Entidades
{
    public class Empresa
    {
        [Key]
        [Display(Name ="Id")]
        [Required]
        public int IdEmpresa { get; set; }

        [Display(Name ="RazonSocial")]
        [Required(ErrorMessage ="Debe de ingresar la razon social de la empresa")]
        [MaxLength(50,ErrorMessage ="El campo no debe de tener mas de 50 caracteres")]
        public string RazonSocial { get; set;  }

        [Display(Name ="RUC")]
        [Required(ErrorMessage ="Debe de ingresar el RUC de la empresa")]
        [MaxLength(15,ErrorMessage ="El campo no debe de tener mas de 50 caracteres")]
        public string RUC { get; set; }

        [Display(Name ="Direccion")]
        [Required(ErrorMessage ="Debe de ingresar la direccion")]
        [MaxLength(35,ErrorMessage ="El campo no debe de tener mas de 35 caracteres")]
        public string Direccion { get; set;  }

        public virtual ICollection<Colaborador> Colaborador { get; set; }




    }
}
