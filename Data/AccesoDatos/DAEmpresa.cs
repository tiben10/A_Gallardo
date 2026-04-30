using WebAppIndustriaJFTDS_II_26_I.Models.Entidades;

namespace WebAppIndustriaJFTDS_II_26_I.Data.AccesoDatos
{
    public class DAEmpresa
    {
        public IEnumerable<Empresa> GetEmpresa()
        {
            var ListadoEmp=new List<Empresa>();
            using (var db=new ApplicationDbContext())
            {
                ListadoEmp=db.Empresa.ToList();
            }
            return ListadoEmp;

        }
    }
}
