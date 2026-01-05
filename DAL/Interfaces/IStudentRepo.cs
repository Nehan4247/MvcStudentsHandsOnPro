using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IStudentRepo
    {
        Task AddStudent(Students stu);

        Task<IEnumerable<Students>> GetAllStudents();

        Task<Students> GetStudentById(int Id);

        Task UpdateStudent(Students stu);

        Task DeleteStudent(int Id);

    }
}
