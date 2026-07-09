using System;
using System.Collections.Generic;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Services
{
    internal class SemesterService
    {
        private readonly SemesterRepository _repository;

        public SemesterService()
        {
            _repository = new SemesterRepository();
        }

        public List<Semester> GetAllSemesters()
        {
            return _repository.GetAll();
        }

        public Semester GetSemesterById(string semesterId)
        {
            return _repository.GetById(semesterId);
        }

        public bool SaveSemester(Semester semester, bool isNew, out string errorMessage)
        {
            errorMessage = null;

            if (semester == null)
            {
                errorMessage = "Du lieu hoc ky khong hop le.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(semester.SemesterId))
            {
                errorMessage = "Ma hoc ky khong duoc de trong.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(semester.Name))
            {
                errorMessage = "Ten hoc ky khong duoc de trong.";
                return false;
            }

            if (semester.EndDate.Date <= semester.StartDate.Date)
            {
                errorMessage = "Ngay ket thuc hoc ky phai sau ngay bat dau.";
                return false;
            }

            if (semester.RegistrationOpenDate.Date < semester.StartDate.Date ||
                semester.RegistrationCloseDate.Date > semester.EndDate.Date ||
                semester.RegistrationCloseDate.Date <= semester.RegistrationOpenDate.Date)
            {
                errorMessage = "Thoi gian dang ky phai nam trong khoang thoi gian cua hoc ky.";
                return false;
            }

            if (isNew)
            {
                if (_repository.GetById(semester.SemesterId) != null)
                {
                    errorMessage = "Ma hoc ky da ton tai.";
                    return false;
                }
            }
            else if (_repository.GetById(semester.SemesterId) == null)
            {
                errorMessage = "Khong tim thay hoc ky can cap nhat.";
                return false;
            }

            string excludeId = isNew ? null : semester.SemesterId;
            if (_repository.ExistsOverlappingRegistration(excludeId, semester.RegistrationOpenDate, semester.RegistrationCloseDate))
            {
                errorMessage = "Thoi gian dang ky bi trung voi hoc ky khac.";
                return false;
            }

            if (isNew)
            {
                _repository.Insert(semester);
            }
            else
            {
                _repository.Update(semester);
            }

            return true;
        }

        public void DeleteSemester(string semesterId)
        {
            _repository.Delete(semesterId);
        }
    }
}
