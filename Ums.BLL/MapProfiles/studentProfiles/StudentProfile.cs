using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ums.BLL.DataTransferObject.StudentDto;

using Ums.DAL.Models;

namespace Ums.BLL.MapProfiles.studentProfiles
{
    public class StudentProfile:Profile
    {
 
         public StudentProfile()
        {
           
            CreateMap<Student, StudentsDetails>()
                .ForMember(des=>des.Name,o=>o.MapFrom(src=>src.FName+" "+src.LName));
            CreateMap<CreateStudent, Student>();
            CreateMap<Student, StudentDetails>().ReverseMap();
        

        }
    }
}
