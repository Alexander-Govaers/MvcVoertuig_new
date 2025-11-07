using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MvcVoertuig.ModelValidations
{
    public class BuildYearModelValidator : Attribute, IModelValidator
    {
        public IEnumerable<ModelValidationResult> Validate(ModelValidationContext context)
        {
            List<ModelValidationResult> list = new List<ModelValidationResult>();

            if (!string.IsNullOrEmpty(context.Model.ToString()))
            {
                if (int.TryParse(context.Model.ToString(), out int year))
                {
                    int yearNow = DateTime.Now.Year;
                    if (year < 1900 || year > yearNow)
                    {
                        list.Add(new ModelValidationResult("", "Het bouwjaar mag niet voor 1900 liggen of niet in de toekomst"));
                    }
                }
                else
                {
                    list.Add(new ModelValidationResult("", "Gelieve een geldig jaartal in te geven"));

                }
            }

            return list;
        }
    }
}
