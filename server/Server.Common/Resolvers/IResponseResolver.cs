using Microsoft.AspNetCore.Mvc;
using Server.Models.Response;

namespace Server.Common.Resolvers
{
    public interface IResponseResolver
    {
        IActionResult Resolve(Response response);
    }
}