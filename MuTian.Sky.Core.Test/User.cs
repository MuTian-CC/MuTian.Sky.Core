using MuTian.Sky.Core.Dependency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Core.Test
{
    public class User:IDependencyTransient
    {
        public int Id { get; set; }
    }

    public class UserScoped : IDependencyScoped
    {
        public int Id { get; set; }
    }

    public class UserSingleton : IDependencySingleton
    {
        public int Id { get; set; }
    }
}
