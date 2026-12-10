using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common;
using Apps.Utilities.Models.Contexts;
using Apps.Utilities.Utils;

namespace Apps.Utilities.Actions
{
    [ActionList("Miscellaneous")]
    public class Contexts : BaseInvocable
    {
        public Contexts(InvocationContext invocationContext) : base(invocationContext)
        {
        }

        [Action("Get flight context", Description = "Get various variables that have to do with the flight including IDs, URLs, etc.")]
        public FlightContext GetFlightContext()
        {            
            return new()
            {
                FlightId = InvocationContext.Flight?.Id,
                FlightUrl = FlyUrlRewriter.RewriteUrl(InvocationContext.Flight?.Url),
                BirdId = InvocationContext.Bird?.Id.ToString(),
                BirdName = InvocationContext.Bird?.Name,
                NestId = InvocationContext.Workspace?.Id.ToString(),
                NestName = InvocationContext.Workspace?.Name,
                TriggeredByUserEmail = InvocationContext.Flight?.TriggeredByUser?.Email,
                TriggeredByUserName = InvocationContext.Flight?.TriggeredByUser?.FirstName is not null ? (InvocationContext.Flight?.TriggeredByUser?.FirstName + " " + InvocationContext.Flight?.TriggeredByUser?.LastName) : null,
            };
        }
    }
}
