using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Silogik.MAPS.Application.DTOs
{
    public record APIError( string code, string message, Dictionary<string,string> detail, string? traceId);
}
