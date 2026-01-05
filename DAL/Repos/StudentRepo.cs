using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class StudentRepo : IStudentRepo
    {
        public readonly AppDatabase _stu;
        public StudentRepo(AppDatabase db)
        {
            _stu = db;
        }

        public async Task AddStudent(Students obj)
        {
            await _stu.students.AddAsync(obj);
            await _stu.SaveChangesAsync();
        }

        public async Task<IEnumerable<Students>> GetAllStudents()
        {
            return await _stu.students.ToListAsync();                        
        }

        public async Task<Students> GetStudentById(int Id)
        {
            return await _stu.students.FindAsync(Id);
        }

        public async Task UpdateStudent(Students stu)
        {
            _stu.students.Update(stu);
            await _stu.SaveChangesAsync();
        }

        public async Task DeleteStudent(int Id)
        {
            var res =await _stu.students.FindAsync(Id);
            if(res != null)
            {
                _stu.students.Remove(res);
                await _stu.SaveChangesAsync();
            }
        }
    }
}
