using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TaskFlow.Application.Common.Interfaces;

namespace TaskFlow.Infrastructure.Services
{
    internal class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        public Guid? UserId
        {
            get
            {
                string? userIdClaim = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier).Value;

                return Guid.TryParse(userIdClaim, out Guid userId)
                    ? userId
                    : null;
            }
        }

        public string? Email => throw new NotImplementedException();

        public bool IsAuthenticated => throw new NotImplementedException();
    }
}
