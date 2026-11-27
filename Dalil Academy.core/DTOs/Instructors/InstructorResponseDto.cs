using DalilAcademy.Core.DTOs.Courses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.core.DTOs.Instructors
{

    public record InstructorResponseDto
    (
        int Id,
       string FullName,
       string Email
    );
    }

