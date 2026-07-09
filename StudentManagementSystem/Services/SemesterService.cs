using System;
using System.Collections.Generic;
using StudentManagementSystem.Models;
using StudentManagementSystem.Repositories;

namespace StudentManagementSystem.Services
{
    /// <summary>
    /// Business logic cho UC-06: Manage Semester Configuration (Manage Semester Time).
    /// Tuong ung Main Flow + Alternative Flow A1 trong dac ta use case.
    /// </summary>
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

        /// <summary>
        /// Validate va luu (them moi hoac cap nhat) 1 hoc ky.
        /// Tra ve true neu thanh cong; neu that bai, errorMessage chua ly do (Alternative Flow A1).
        /// </summary>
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

            // Business Rule 1: ngay ket thuc phai sau ngay bat dau
            if (semester.EndDate.Date <= semester.StartDate.Date)
            {
                errorMessage = "Ngay ket thuc hoc ky phai sau ngay bat dau.";
                return false;
            }

            // Business Rule 2: thoi gian dang ky phai nam trong khoang thoi gian cua hoc ky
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

            // Business Rule 3: thoi gian dang ky khong duoc trung voi hoc ky khac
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
