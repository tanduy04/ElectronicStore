using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Images;
using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Application.Features.Accounts;

internal static class AvatarSavingExtensions
{
    /// <summary>
    /// Saves the changes with an optional new avatar. The replaced picture is deleted afterwards,
    /// unless it is the shared default.
    /// </summary>
    public static Task SaveChangesWithAvatarAsync(
        this IAppDbContext db,
        IImageStorage images,
        Account account,
        ImageUpload? avatar,
        CancellationToken cancellationToken) =>
        db.SaveChangesWithImagesAsync(images, ImageFolder.Avatars, async files =>
        {
            if (avatar is not null)
                files.Replace(account.ChangeAvatar(await files.AddAsync(avatar, cancellationToken)));
        }, cancellationToken);
}
