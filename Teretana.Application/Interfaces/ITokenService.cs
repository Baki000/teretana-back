using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Teretana.Domain.Models;

namespace Teretana.Application.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
