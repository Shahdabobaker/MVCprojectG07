using AutoMapper;
using MVCprojectG02.Entities;
using MVCprojectG02.Repositories;
using MVCprojectG02.ViewModels;

namespace MVCprojectG02.Services;

public class MemberService : IMemberService
{
    private const string PhotosFolder = "members";

    private readonly IMemberRepository _memberRepository;
    private readonly IAttachmentService _attachmentService;
    private readonly IMapper _mapper;

    public MemberService(IMemberRepository memberRepository, IAttachmentService attachmentService, IMapper mapper)
    {
        _memberRepository = memberRepository;
        _attachmentService = attachmentService;
        _mapper = mapper;
    }

    public IEnumerable<MemberViewModel> GetAllMembers()
    {
        var members = _memberRepository.GetAll();
        return _mapper.Map<IEnumerable<MemberViewModel>>(members);
    }

    public MemberDetailsViewModel? GetMemberDetails(int id)
    {
        if (id <= 0)
            return null;

        var member = _memberRepository.GetByIdWithMemberships(id);
        if (member is null)
            return null;

        return _mapper.Map<MemberDetailsViewModel>(member);
    }

    public async Task<(bool Success, string? Error)> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
    {
        if (_memberRepository.EmailExists(model.Email))
            return (false, "This email is already used by another member.");

        if (_memberRepository.PhoneExists(model.Phone))
            return (false, "This phone is already used by another member.");

        string? photoName = null;

        if (model.PhotoFile is not null && model.PhotoFile.Length > 0)
        {
            using var stream = model.PhotoFile.OpenReadStream();
            photoName = await _attachmentService.UploadAsync(stream, model.PhotoFile.FileName, PhotosFolder, ct);

            if (photoName is null)
                return (false, "Photo upload failed. Use a JPG or PNG image up to 5 MB.");
        }

        var member = _mapper.Map<Member>(model);
        member.CreatedAt = DateTime.Now;
        member.Photo = photoName;

        if (!_memberRepository.Add(member))
        {
            if (photoName is not null)
                _attachmentService.Delete(photoName, PhotosFolder);

            return (false, "Failed to create the member.");
        }

        return (true, null);
    }

    public EditMemberViewModel? GetMemberForEdit(int id)
    {
        if (id <= 0)
            return null;

        var member = _memberRepository.GetById(id);
        if (member is null)
            return null;

        return _mapper.Map<EditMemberViewModel>(member);
    }

    public bool? UpdateMember(int id, EditMemberViewModel model, out string? error)
    {
        error = null;

        var member = _memberRepository.GetById(id);
        if (member is null)
            return null;

        if (_memberRepository.EmailExists(model.Email, id))
        {
            error = "This email is already used by another member.";
            return false;
        }

        if (_memberRepository.PhoneExists(model.Phone, id))
        {
            error = "This phone is already used by another member.";
            return false;
        }

        _mapper.Map(model, member);
        member.UpdatedAt = DateTime.Now;

        return _memberRepository.Update(member);
    }

    public bool DeleteMember(int id, out string? error)
    {
        error = null;

        var member = _memberRepository.GetById(id);
        if (member is null)
        {
            error = "Member was not found.";
            return false;
        }

        if (_memberRepository.HasActiveMembership(id))
        {
            error = "Can't delete a member with an active membership.";
            return false;
        }

        var photo = member.Photo;
        var deleted = _memberRepository.Delete(id);

        if (deleted && !string.IsNullOrEmpty(photo))
            _attachmentService.Delete(photo, PhotosFolder);

        return deleted;
    }
}