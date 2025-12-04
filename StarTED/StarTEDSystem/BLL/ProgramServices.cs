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

        public List<School> GetSchool()
        {
            return _context.Schools
                           .OrderBy(s => s.SchoolName)
                           .ToList();
        }

        public List<StarTEDSystem.Entities.Program> Program_ByName (string partialName)
        {
            return _context.Programs
                           .Include(p => p.SchoolCode)
                           .OrderBy(p => p.ProgramName)
                           .ToList();
        }

        public StarTEDSystem.Entities.Program Program_Get (int programID)
        {
            return (Program)_context.Programs.Include(p => p.SchoolCode).Where(p => p.ProgramID == programID);
        }

        public int Program_CourseCount (int programID)
        {
            return _context.ProgramCourses
                           .Count(p => p.ProgramID == programID);
        }
    }
}
