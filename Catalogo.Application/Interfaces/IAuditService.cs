using System;
using System.Collections.Generic;
using System.Text;

namespace Catalogo.Application.Interfaces
{
    public interface IAuditService
    {
        Task RegistrarLog(string action, string userId, string payload);
    }
}
