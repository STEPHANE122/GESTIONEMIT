using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(GESTIONEMIT.Startup))]
namespace GESTIONEMIT
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
