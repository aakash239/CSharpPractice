namespace HRAdministrationAPI
{
    public class EmpolyeeBase : IEmployee
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public virtual decimal Salary { get; set; }
    }
}