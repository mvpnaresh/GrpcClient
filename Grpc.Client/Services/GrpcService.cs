using Grpc.Net.Client;
using Grpc.Service;

namespace Grpc.Client.Services
{
    public class GrpcService : IGrpcService
    {
        public string CallIntoGrpcService(string name)
        {
            var channel = GrpcChannel.ForAddress("https://localhost:32771");
            var client = new Greeter.GreeterClient(channel);

            var reply = client.SayHello(new HelloRequest { Name = name });
            return reply.Message;
        }
    }
}
