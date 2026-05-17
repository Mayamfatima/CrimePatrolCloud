namespace CrimePatrol.API.Models
{
    public class OTPVerification
    {
        public int Id { get; set; }

        public string Email { get; set; }

        public string OTP { get; set; }

        public DateTime ExpiryTime { get; set; }
    }
}