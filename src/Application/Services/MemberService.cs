using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services;

public class MemberService
{
    private readonly IMemberRepository _memberRepository;

    public MemberService(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
    {
        var members = await _memberRepository.GetAllAsync();
        return members.Select(MapToDto);
    }

    public async Task<MemberDto?> GetMemberByIdAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        return member != null ? MapToDto(member) : null;
    }

    public async Task<MemberDto> CreateMemberAsync(MemberDto memberDto)
    {
        var member = Member.Create(
            memberDto.FirstName,
            memberDto.LastName,
            memberDto.Email,
            memberDto.PhoneNumber
        );
        
        var createdMember = await _memberRepository.AddAsync(member);
        return MapToDto(createdMember);
    }

    public async Task UpdateMemberAsync(int id, string email, string phone)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
            throw new Exception("Member not found");

        member.UpdateContactInfo(email, phone);
        await _memberRepository.UpdateAsync(member);
    }

    public async Task UpdateContactInfoAsync(int id, string email, string phoneNumber)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
            throw new Exception("Member not found");

        member.UpdateContactInfo(email, phoneNumber);
        await _memberRepository.UpdateAsync(member);
    }

    public async Task DeactivateMemberAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
            throw new Exception("Member not found");

        member.Deactivate();
        await _memberRepository.UpdateAsync(member);
    }

    public async Task ActivateMemberAsync(int id)
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null)
            throw new Exception("Member not found");

        member.Activate();
        await _memberRepository.UpdateAsync(member);
    }

    public async Task DeleteMemberAsync(int id)
    {
        await _memberRepository.DeleteAsync(id);
    }

    private static MemberDto MapToDto(Member member) => new()
    {
        Id = member.Id,
        FirstName = member.Name.FirstName,
        LastName = member.Name.LastName,
        Email = member.Email.Value,
        PhoneNumber = member.PhoneNumber.Value,
        RegistrationDate = member.RegistrationDate
    };
}
