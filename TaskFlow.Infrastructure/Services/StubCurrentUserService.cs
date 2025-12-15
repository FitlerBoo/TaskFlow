using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Application.Common.Interfaces;

namespace TaskFlow.Application.Services
{
    internal class StubCurrentUserService : ICurrentUserService
    {
        private readonly Guid _userId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        private const string _userEmail = "test@taskflow.com";

        public Guid? UserId => _userId;

        public string? Email => _userEmail;

        public bool IsAuthenticated => true;
        public List<string> GetUserRoles() => ["User", "Admin"];
    }
}
