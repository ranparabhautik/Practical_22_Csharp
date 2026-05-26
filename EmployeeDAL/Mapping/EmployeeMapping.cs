using AutoMapper;
using EmployeeDAL.Model.DTOs;
using Practical_22.Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeDAL.Mapping
{
    public class EmployeeMapping:Profile
    {
        public EmployeeMapping()
        {
            CreateMap<Employee, EmployeeDTO>().ReverseMap();
        }
    }
}
