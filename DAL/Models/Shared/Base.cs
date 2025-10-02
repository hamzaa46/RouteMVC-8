namespace DAL.Models.Shared
{
    public class Base
    {
        public int Id { get; set; }
        public int CreatedBy { get; set; }//User id
        public DateTime? CreatedOn { get; set; }
        public int ModifiedBy { get; set; }//User id
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; } // Soft delete 

    }
}
