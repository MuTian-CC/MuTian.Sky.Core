using Autofac;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyModel;
using MuTian.Sky.Core.Dependency;
using System.Runtime.Loader;

namespace MuTian.Sky.Core
{
    public class MuTianAutomaticInjectionModule:Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            var compileLibraries = DependencyContext.Default.CompileLibraries
                .Where(x => !x.Serviceable && x.Type == "project")
                .ToList();
            List<System.Reflection.Assembly> assemblies = new();
            foreach (var compliation in compileLibraries)
            {
                assemblies.Add(AssemblyLoadContext.Default.LoadFromAssemblyName(new System.Reflection.AssemblyName(compliation.Name)));
            }
            var assembliesArray = assemblies.ToArray();
            builder.RegisterAssemblyTypes(assembliesArray)
                .Where(x => !x.IsAbstract && x.IsAssignableTo<IDependencyTransient>())
                .AsSelf()
                .AsImplementedInterfaces()
                .InstancePerDependency()
                .PropertiesAutowired();

            builder.RegisterAssemblyTypes(assembliesArray)
               .Where(x => !x.IsAbstract && x.IsAssignableTo<IDependencyScoped>())
               .AsSelf()
               .AsImplementedInterfaces()
               .InstancePerLifetimeScope()
               .PropertiesAutowired();
            builder.RegisterAssemblyTypes(assembliesArray)
               .Where(x => !x.IsAbstract && x.IsAssignableTo<IDependencySingleton>())
               .AsSelf()
               .AsImplementedInterfaces()
               .SingleInstance()
               .PropertiesAutowired();
            builder.RegisterAssemblyTypes(assembliesArray)
                    .Where(type => type.IsAbstract == false && type.IsAssignableTo(typeof(ControllerBase)))
                    .AsSelf()
                    .InstancePerDependency()
                    .PropertiesAutowired();
        }
    }
}
