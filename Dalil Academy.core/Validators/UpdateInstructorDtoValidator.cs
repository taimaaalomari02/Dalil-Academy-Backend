using Dalil_Academy.core.DTOs.Instructors;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.core.Validators
{
    public class UpdateInstructorDtoValidator : AbstractValidator<UpdateInstructorDto>
    {
        public UpdateInstructorDtoValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(100).WithMessage("Full name must not exceed 100 characters.");
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

        }
    }
        }
