namespace InspectionBooking.Auth;

public static class Roles
{
    public const string Receiver = "Receiver";
    public const string Expert = "Expert";
    public const string Staff = Receiver + "," + Expert;
}
