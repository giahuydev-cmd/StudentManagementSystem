using System.Collections.Generic;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Controllers
{
    /// <summary>
    /// Lop trung gian giua View (FrmSemester) va Service, theo mo hinh MVC.
    /// View chi duoc goi Controller, khong duoc goi truc tiep Service/Repository.
    /// </summary>
    internal class SemesterController
    {
        private readonly SemesterService _service;

        public SemesterController()
        {
            _service = new SemesterService();
        }

        public List<Semester> GetAllSemesters()
        {
            return _service.GetAllSemesters();
        }

        public Semester GetSemesterById(string semesterId)
        {
            return _service.GetSemesterById(semesterId);
        }

        public bool SaveSemester(Semester semester, bool isNew, out string errorMessage)
        {
            return _service.SaveSemester(semester, isNew, out errorMessage);
        }

        public void DeleteSemester(string semesterId)
        {
            _service.DeleteSemester(semesterId);
        }
    }
}
