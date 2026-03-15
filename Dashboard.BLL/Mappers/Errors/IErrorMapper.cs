using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dashboard.Common;
using FluentValidation.Results;
namespace Dashboard.BLL
{
    public interface IErrorMapper
    {
         Dictionary<string, List<Error>> MapError(ValidationResult validationResult);
    }
}
