using Grpc.Client.Services;
using Microsoft.AspNetCore.Mvc;

namespace Grpc.Client.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IGrpcService _grpcService;

        public WeatherForecastController(IGrpcService grpcService)
        {
            _grpcService = grpcService;
        }


        [HttpPost("CallIntoGrpcService")]
        public string CallIntoGrpcService(string name)
        {
            return _grpcService.CallIntoGrpcService(name);
        }

    }
}
