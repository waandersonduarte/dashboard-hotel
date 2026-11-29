using System.Net;

namespace HotelDashboard.Domain.Exceptions;

public class InvalidLoginException : HotelDashboardException
{
    public override List<string> GetErrorMessages() => ["E-mail ou senha inválidos."];

    public override HttpStatusCode GetStatusCode() => HttpStatusCode.Unauthorized;
}