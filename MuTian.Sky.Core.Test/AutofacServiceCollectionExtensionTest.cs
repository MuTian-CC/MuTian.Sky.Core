using Autofac;

namespace MuTian.Sky.Core.Test
{
    public class AutofacServiceCollectionExtensionTest
    {
        [Fact]
        public void AddAutomaticInjectionModuleTest()
        {
            IContainer container;
            ContainerBuilder builder = new ContainerBuilder();
            builder.RegisterModule<MuTianAutomaticInjectionModule>();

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
