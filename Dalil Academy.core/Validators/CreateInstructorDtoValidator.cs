using Dalil_Academy.core.DTOs.Instructors;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dalil_Academy.core.Validators
{
    public class CreateInstructorDtoValidator : AbstractValidator<CreateInstructorDto>
    {
        public CreateInstructorDtoValidator()
        {
            RuleFor(i =>i.FullName).NotEmpty().WithMessage("FullName is required.")
                .MaximumLength(100).WithMessage("FullName must not exceed 100 characters.");
            RuleFor(i =>i.Email).NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.").EmailAddress();
        }
    }
}
