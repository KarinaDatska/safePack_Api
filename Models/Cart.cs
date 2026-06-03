namespace pakyvalniMaterialuApi.Models
{
    public class Cart
    {
        public int Id { get; set; }

        // Рядок, щоб можна було зберігати або UserId, або TelegramChatId, або GuestGuid
        public string UserId { get; set; } = null!;

        // Навігаційна властивість: у кошику є список елементів
        public List<CartItem> Items { get; set; } = new();
    }
}