using Humanizer;
using InsightFlow.Application.Common;
using InsightFlow.Application.Interfaces;
using InsightFlow.Common.Constants;
using InsightFlow.Common.Cqrs.Commands;
using InsightFlow.Domain.Common;
using InsightFlow.Domain.Entities;
using InsightFlow.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace InsightFlow.Application.Features.Users.Commands.UpdateProfileImage;

public class UpdateProfileImageCommandHandler : ICommandHandler<UpdateProfileImageCommand, DomainResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProfileImageCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DomainResult> HandleAsync(UpdateProfileImageCommand request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.UserRepository.GetOneAsync(
            user => user.Uuid == request.Uuid,
            cancellationToken: cancellationToken);

        if (user is null)
        {
            var message = string.Format(
                StringConstants.EntityNotFoundByUuidTemplate,
                nameof(User).Humanize(LetterCasing.LowerCase),
                request.Uuid);

            return DomainResult.CreateBaseFailure(message, StatusCodes.Status404NotFound);
        }

        var currentImage = await _unitOfWork
            .ImageRepository
            .GetOneAsync(
                image => image.Type == ImageType.ProfileImage && image.OwnerId == user.Id,
                cancellationToken: cancellationToken);

        if (currentImage is not null)
        {
            _unitOfWork.ImageRepository.Delete(currentImage);
        }

        var imageFileExtension = Path.GetExtension(request.ImageFile.FileName).ToLowerInvariant().TrimStart('.');

        if (string.IsNullOrEmpty(imageFileExtension) || !ApplicationConstants.ValidProfileImageFormats.Contains(imageFileExtension))
        {
            var message = string.Format(
                StringConstants.InvalidProfileImageFormatMessage,
                imageFileExtension,
                string.Join(", ", ApplicationConstants.Jpeg, ApplicationConstants.Png));

            return DomainResult.CreateBaseFailure(message, StatusCodes.Status400BadRequest);
        }

        await using var memoryStream = new MemoryStream();

        await request.ImageFile.OpenReadStream().CopyToAsync(memoryStream, cancellationToken);

        var profileImageBytes = memoryStream.ToArray();

        var imageFormat = imageFileExtension == ApplicationConstants.Jpg ? ApplicationConstants.Jpeg : imageFileExtension;

        var profileImage = new Image
        {
            ImageBytes = profileImageBytes,
            ImageFormat = imageFormat,
            OwnerId = user.Id,
            Type = ImageType.ProfileImage
        };

        await _unitOfWork.ImageRepository.CreateAsync(profileImage, cancellationToken);

        user.PrepareForUpdate();

        await _unitOfWork.CommitChangesAsync(cancellationToken);

        return DomainResult.CreateBaseSuccess(StringConstants.SuccessfulProfileImageUploadMessage, StatusCodes.Status200OK);
    }
}