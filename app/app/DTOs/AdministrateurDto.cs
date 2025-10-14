namespace MonResto.API.Dto
{
    public class AdministrateurDto
    {
        public Guid? Id { get; set; }
        public string Nom { get; set; }
        public string Email { get; set; }

        // ← Add this so the binder can pick up the incoming "password" JSON
        public string Password { get; set; }
    }
}