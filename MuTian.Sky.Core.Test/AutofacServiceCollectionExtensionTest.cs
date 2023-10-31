using Autofac;
using Autofac.Core;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MuTian.Sky.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Core.Test
{
    public class AutofacServiceCollectionExtensionTest
    {
        [Fact]
        public void AddAutomaticInjectionModuleTest()
        {
            IContainer container;
            ServiceCollection services = new ServiceCollection();
            ContainerBuilder builder = new ContainerBuilder();
            services.AddAutomaticInjectionModule(builder);

            container = builder.Build();

            var user1 = container.Resolve<User>();
            var user2 = container.Resolve<User>();
            Assert.NotEqual(user1, user2);

            var userScoped1 = container.Resolve<UserScoped>();
            var userScoped2 = container.Resolve<UserScoped>();
            Assert.Equal(userScoped1, userScoped2);

            using (var scope = container.BeginLifetimeScope()) { 
                var userScoped3 = scope.Resolve<UserScoped>();
                Assert.NotEqual(userScoped3, userScoped2);
            }

            var userSingleton1 = container.Resolve<UserSingleton>();
            var userSingleton2 = container.Resolve<UserSingleton>();
            Assert.Equal(userSingleton1, userSingleton2);

            using (var scope2 = container.BeginLifetimeScope())
            {
                var userSingleton3 = scope2.Resolve<UserSingleton>();
                Assert.Equal(userSingleton1, userSingleton3);
            }
        }
    }
}
