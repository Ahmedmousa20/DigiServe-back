//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Core.Entities.Admin.Lookup;
//using Core.Models.Admin.Lookup;
//using FluentValidation;

//namespace services.Validation.Lookup
//{
//    public class StatusValidator : AbstractValidator<StatusModel>
//    {
//        public StatusValidator()
//        {
//            RuleFor(x => x.Name)
//                .NotEmpty().WithMessage("Name_is_required")
//                .MaximumLength(250).WithMessage("Name_cannot_exceed_250_characters");

//            RuleFor(x => x.NameAr)
//                .NotEmpty().WithMessage("Arabic_Name_is_required")
//                .MaximumLength(250).WithMessage("Arabic_Name_cannot_exceed_250_characters");

//            RuleFor(x => x.IsActive)
//                .Must(x => x == true || x == false)
//                .WithMessage("IsActive_must_be_true_or_false");
//        }
//    }

//}
