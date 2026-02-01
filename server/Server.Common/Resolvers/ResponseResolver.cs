using Microsoft.AspNetCore.Mvc;
using Server.Models.Response;

namespace Server.Common.Resolvers
{
    public class ResponseResolver : ControllerBase, IResponseResolver
    {
        public IActionResult Resolve(Response response)
        {
            return response.Status switch
            {
                "OK" => Ok(response),
                _ => BadRequest(response)
            };
        }
    }
}
