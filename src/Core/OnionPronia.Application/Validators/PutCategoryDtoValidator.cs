using FluentValidation;
using OnionPronia.Application.DTOs.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionPronia.Application.Validators
{
    public class PutCategoryDtoValidator:AbstractValidator<PutCategoryDto>
    {
        private const int MAX_LIMIT = 150;
        private const int MIN_LIMIT = 2;
        public PutCategoryDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                    .WithMessage("name is required")
                //.MaximumLength(150)
                //    .WithMessage("150 olar max")
                //.MinimumLength(2)
                //    .WithMessage("min 2 olar")
                .MaximumLength(MAX_LIMIT)
                    .WithMessage("150 olar max")
                .MinimumLength(MIN_LIMIT)
                    .WithMessage("min 2 olar")
                .Matches(@"^[A-Za-z0-9\s]*$");
        }
    }
}
