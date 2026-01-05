using DAL.Interfaces;
using DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace MvcStudentsHandsOnPro.Controllers
{
    public class StdController : Controller
    {
        public readonly IStudentRepo _rep;
        public StdController(IStudentRepo rep)
        {
            _rep = rep;
        }
        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();   // View Add
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent(Students obj)
        {
            if (obj == null)
            {
                return BadRequest();
            }
            //await _rep.AddStudent(obj);
            await _rep.AddStudent(obj);
            return View();   // View Add
        }

        [HttpGet]

        public async Task<IActionResult> GetAllStudents()
        {
            var data = await _rep.GetAllStudents();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetDataByID(int Id)
        {
            var data = await _rep.GetStudentById(Id);
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateStudent(int id)
        {
            var data = await _rep.GetStudentById(id);
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStudent(Students obj)
        {
            if (obj == null)
            {
                return BadRequest();
            }
            await _rep.UpdateStudent(obj);
            return RedirectToAction("GetAllStudents");
        }


        [HttpPost]
        public async Task<IActionResult> DeleteStudent(Students obj)
        {
            await _rep.DeleteStudent(obj.Id);
            return RedirectToAction("GetAllStudents");
        }



    }
}
