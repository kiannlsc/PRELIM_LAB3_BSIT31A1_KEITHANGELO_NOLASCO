namespace PRELIM_LAB3_BSIT31A1_KEITHANGELO_NOLASCO.Models
{
    public class Customer : BaseEntity
    {
        public int CustomerId { get; set; }

        public override string GetDescription()
        {
            return $"Regular Customer, {GetFullName()} {GetAge()} {CustomerId}";
        }
    }
}
