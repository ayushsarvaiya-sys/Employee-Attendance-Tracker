using AutoMapper;
using Backend.DTOs;
using Backend.Models;

namespace Backend.Mappings
{
    public class AppProfile : Profile
    {
        public AppProfile()
        {
            // Employee Mappings
            CreateMap<Employees, EmployeeGetDto>()
                .ForMember(dest => dest.PolicyName, opt => opt.MapFrom(src => src.Policy.Name));
            CreateMap<EmployeeCreateDto, Employees>();

            // Attendance Record Mappings
            CreateMap<AttendanceRecords, AttendanceRecordGetDto>()
                .ForMember(dest => dest.EmployeeFullName, opt => opt.MapFrom(src => src.Employee.FirstName + " " + src.Employee.LastName));
            CreateMap<AttendanceRecordCreateDto, AttendanceRecords>();

            // Policy Mappings
            CreateMap<Policies, PolicyGetDto>();
        }
    }
}
