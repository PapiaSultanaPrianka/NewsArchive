using BLL.Validations;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;

namespace NewsArchive.Auth
{
    public class UniqueEmailAdapterProvider : IValidationAttributeAdapterProvider
    {
        private readonly ValidationAttributeAdapterProvider standard = new();

        public IAttributeAdapter? GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer? stringLocalizer) =>
            attribute is UniqueEmail email
                ? new UniqueEmailAdapter(email, stringLocalizer)
                : standard.GetAttributeAdapter(attribute, stringLocalizer);

        private sealed class UniqueEmailAdapter : AttributeAdapterBase<UniqueEmail>
        {
            public UniqueEmailAdapter(UniqueEmail attribute, IStringLocalizer? stringLocalizer) : base(attribute, stringLocalizer)
            {
            }

            public override void AddValidation(ClientModelValidationContext context)
            {
            }

            public override string GetErrorMessage(ModelValidationContextBase context) =>
                GetErrorMessage(context.ModelMetadata, context.ModelMetadata.GetDisplayName());
        }
    }
}
