using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class Banner : SoftDeletableEntity
{
    public int BannerId { get; set; }

    public string? BannerName { get; set; }

    public string? ImageUrl { get; set; }
}
