using Autofac;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;
using MuTian.Sky.Core.Dependency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;

namespace MuTian.Sky.Core.Extensions
{
    public static class AutofacServiceCollectionExtension
    {
        public static IServiceCollection AddAutomaticInjectionModule(this IServiceCollection services, ContainerBuilder builder)
        {
            //var compileLibraries = DependencyContext.Default.RuntimeLibraries
            //    .Where(x => !x.Serviceable && x.Type == "project")
            //    .ToList();
            var compileLibraries = DependencyContext.Default.CompileLibraries
                .Where(x => !x.Serviceable && x.Type == "project")
                .ToList();
            List<Assembly> assemblies = new();
            foreach (var compliation in compileLibraries)
            {
                assemblies.Add(AssemblyLoadContext.Default.LoadFromAssemblyName(new AssemblyName(compliation.Name)));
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
            return services;
        }
    }
}
