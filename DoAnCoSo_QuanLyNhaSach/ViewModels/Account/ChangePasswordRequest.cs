namespace DoAnCoSo_QuanLyNhaSach.ViewModels.Account
{
    public class ChangePasswordRequest
    {
        public Guid ID { get; set; }
        public string NewPassword { get; set; }
        public string OldPassword { get; set; }
    }
}
