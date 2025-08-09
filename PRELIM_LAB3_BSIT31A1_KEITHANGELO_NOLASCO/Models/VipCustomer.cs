namespace PRELIM_LAB3_BSIT31A1_KEITHANGELO_NOLASCO.Models
{
    public class VipCustomer : Customer
    {
        public bool IsVip { get; set; } = true;

        public override string GetDescription()
        {
            return $"VIP Customer, {GetFullName()} {GetAge()} {CustomerId}";
        }
    }
}
