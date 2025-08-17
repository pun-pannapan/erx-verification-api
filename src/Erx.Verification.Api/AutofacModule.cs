using Autofac;
using AutoMapper.Contrib.Autofac.DependencyInjection;
using Microsoft.AspNetCore.Http;
using System.Reflection;
using Module = Autofac.Module;

namespace Erx.Verification.Api
{
    public class AutofacModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            var assembly = Assembly.GetExecutingAssembly();
            builder.RegisterAssemblyTypes(assembly)
                .AsImplementedInterfaces();

            builder.RegisterAutoMapper(assembly);
            builder.RegisterModule<Infrastructure.AutofacModule>();
            builder.RegisterType<HttpContextAccessor>().SingleInstance().AsImplementedInterfaces();
        }
    }
}
