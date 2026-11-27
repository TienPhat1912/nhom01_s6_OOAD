// Loaded only by the release rehearsal process, outside the published app.
internal class StartupHook
{
    public static void Initialize() => ClinicBooking.WindowsChecks.Program.Prepare(
        Environment.GetEnvironmentVariable("CLINICBOOKING_SCENARIO")??throw new InvalidOperationException("Missing test scenario."));
}
