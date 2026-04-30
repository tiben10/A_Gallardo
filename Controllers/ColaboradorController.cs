using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices.Marshalling;
using WebAppIndustriaJFTDS_II_26_I.Data.AccesoDatos;
using WebAppIndustriaJFTDS_II_26_I.Models.Entidades;

namespace WebAppIndustriaJFTDS_II_26_I.Controllers
{
    public class ColaboradorController : Controller
    {
        public IActionResult ListadoColaborador()
        {
            var model=new DAColaborador();
            var listado = model.GetColaborador();
            return View(listado);
        }
        public IActionResult ListadoColaboradorVB()
        {
            var model=new DAColaborador();
            ViewBag.Colaborador = model.GetColaborador();
            return View();
        }
        public IActionResult Create()
        {
            var ObjEmp=new DAEmpresa();
            ViewBag.ObjEmp = ObjEmp.GetEmpresa();
            
            return View(); 
        }
        [HttpPost]
        public IActionResult Create(Colaborador Entidad)
        {
            Entidad.FechaRegistro=DateTime.Now;
            var ObjCreate=new DAColaborador();
            var model=ObjCreate.InsertColaborador(Entidad);
            if (model > 0)
            {
                return RedirectToAction("ListadoColaborador");
            }
            else {
                return View(model);
            }

        }
        public IActionResult Details(int id)
        {
            var ColabDet = new DAColaborador();
            var model = ColabDet.GetIdColaborador(id);
            return View(model);
        }
        public IActionResult Edit(int id)
        {
            var EmpDA=new DAEmpresa();
            ViewBag.Empresa=EmpDA.GetEmpresa();

            var ColabDA=new DAColaborador();
            var model = ColabDA.GetIdColaborador(id);
            return View(model);
        }
        [HttpPost]
        public IActionResult Edit(Colaborador entity)
        {
            entity.Modificacion = DateTime.Now;
            var ColEdit = new DAColaborador();
            var resultado = ColEdit.UpdateColaborador(entity);
            if(resultado)
            {
                return RedirectToAction("ListadoColaborador");
            }
            else
            {
                return View(entity);
            }
        }
        public IActionResult Delete(int id)
        {
            var model = new DAColaborador();
            var resultado=model.GetIdColaborador(id);
            return View(resultado);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var DeleteColaborador = new DAColaborador();
            var model=DeleteColaborador.DeleteColaborador(id);
            return RedirectToAction("ListadoColaborador");
        }
    }
}
