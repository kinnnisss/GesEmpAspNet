using GesEmpAspNet.Services;

namespace GesEmpAspNet.Services.Impl
{
    public class GenerateNumeroService : IGenerateNumeroService
    {
        public string GenerateNumeroCompte()
        {
            
            return $"EMP-{DateTime.Now:yyyyMMddHHmmssfff}";
        }
    }
}
