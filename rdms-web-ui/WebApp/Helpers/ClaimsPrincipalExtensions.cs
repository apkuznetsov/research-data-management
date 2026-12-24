using System.Security.Claims;

namespace Webapp.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>Current user id taken from the Identity cookie (ClaimTypes.NameIdentifier).</summary>
        public static int GetUserId(this ClaimsPrincipal principal)
        {
            var raw = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(raw, out var id) ? id : 0;
        }
    }
}
