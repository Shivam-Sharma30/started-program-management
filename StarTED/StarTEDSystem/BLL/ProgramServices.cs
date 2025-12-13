using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StarTEDSystem.DAL;
using StarTEDSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace StarTEDSystem.BLL
{
    public class ProgramServices
    {
        private readonly StarTEDContext _context;

        internal ProgramServices(StarTEDContext context)
        {
            _context = context;
        }

        public School School_Get (string schoolCode)
        {
            return _context.Schools
                           .FirstOrDefault(s => s.SchoolCode == schoolCode);
        }

        public List<StarTEDSystem.Entities.Program> Programs_thatContain(string searchTerm)
        {
            return _context.Programs
                           .Where(p => p.ProgramName
                           .Contains(searchTerm))
                           .OrderBy(p => p.ProgramName)
                           .ToList();
        }

        public List<School> School_List()
        {
            return _context.Schools
                           .OrderBy(s => s.SchoolName)
                           .ToList();
        }

        public int Program_CourseCount(int programID)
        {
            return _context.ProgramCourses
                           .Count(p => p.ProgramID == programID);
        }
    }
}
