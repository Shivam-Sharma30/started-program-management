using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StarTEDSystem.DAL;
using StarTEDSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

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
            if (searchTerm == null)
            {
                searchTerm = "";
            }
            return _context.Programs
                           .Where(p => p.ProgramName.Contains(searchTerm))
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

        public StarTEDSystem.Entities.Program Programs_GetbyID(int programID)
        {
            return (Program)_context.Programs
                           .Where(p => p.ProgramID == programID);
        }

        public void Program_Add(StarTEDSystem.Entities.Program item)
        {
            if (Program_Exists(item.ProgramName, item.SchoolCode, 0))
            {
                throw new Exception("A program with this name already exists for the selected school.");
            }

            _context.Programs.Add(item);
            _context.SaveChanges();
        }

        private bool Program_Exists(string programName, string schoolCode, int programID)
        {
            return _context.Programs.Any(p =>
                   p.ProgramName == programName &&
                   p.SchoolCode == schoolCode &&
                   p.ProgramID != programID);
        }

        public int Program_Update(StarTEDSystem.Entities.Program item)
        {
            if (!Program_Exists(item.ProgramName, item.SchoolCode, item.ProgramID))
            {
                throw new Exception("A program with this name doesn't exist.");
            }

            EntityEntry<StarTEDSystem.Entities.Program> updating = _context.Entry(item);
            updating.State = Microsoft.EntityFrameworkCore.EntityState.Modified;

            return _context.SaveChanges();
        }

        public int Program_Delete(int programID)
        {
            int count = Program_CourseCount(programID);

            if (count > 0)
            {
                throw new Exception("Program cannot be deleted because it has associated ProgramCourses.");
            }

            StarTEDSystem.Entities.Program existing = _context.Programs.FirstOrDefault(p => p.ProgramID == programID);

            if (existing == null)
            {
                throw new Exception("Program doesn't exist.");
            }

            EntityEntry<StarTEDSystem.Entities.Program> updating = _context.Entry(existing);
            updating.State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            return _context.SaveChanges();
        }
    }
}
