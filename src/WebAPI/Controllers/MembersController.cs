using System;
using Application.DTOs.Member;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MembersController : ControllerBase
{
    private readonly MemberService _memberService;
    private readonly IMemberRepository _memberRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateMemberDto> _createValidator;
    private readonly IValidator<UpdateMemberDto> _updateValidator;

    public MembersController(
        MemberService memberService, 
        IMemberRepository memberRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<CreateMemberDto> createValidator,
        IValidator<UpdateMemberDto> updateValidator)
    {
        _memberService = memberService;
        _memberRepository = memberRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Отримати всіх членів бібліотеки (через AutoMapper + UoW)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Application.DTOs.Member.MemberDto>>> GetAll()
    {
        var members = await _unitOfWork.Members.GetAllAsync();
        var memberDtos = _mapper.Map<IEnumerable<Application.DTOs.Member.MemberDto>>(members);
        return Ok(memberDtos);
    }

    /// <summary>
    /// Отримати члена за ID (через AutoMapper + UoW)
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Application.DTOs.Member.MemberDto>> GetById(int id)
    {
        var member = await _unitOfWork.Members.GetByIdAsync(id);
        if (member == null)
        {
            return NotFound(new { message = $"Член з ID {id} не знайдений" });
        }

        var memberDto = _mapper.Map<Application.DTOs.Member.MemberDto>(member);
        return Ok(memberDto);
    }

    /// <summary>
    /// Отримати члена за email (через AutoMapper + UoW)
    /// </summary>
    [HttpGet("by-email/{email}")]
    public async Task<ActionResult<Application.DTOs.Member.MemberDto>> GetMemberByEmail(string email)
    {
        var member = await _unitOfWork.Members.GetByEmailAsync(email);
        
        if (member == null)
        {
            return NotFound(new { message = $"Член з email {email} не знайдений" });
        }

        var memberDto = _mapper.Map<Application.DTOs.Member.MemberDto>(member);
        return Ok(memberDto);
    }

    /// <summary>
    /// Отримати активних членів (через AutoMapper + UoW)
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<Application.DTOs.Member.MemberDto>>> GetActiveMembers()
    {
        var members = await _unitOfWork.Members.GetActiveMembersAsync();
        var memberDtos = _mapper.Map<IEnumerable<Application.DTOs.Member.MemberDto>>(members);
        return Ok(memberDtos);
    }

    /// <summary>
    /// Створити нового члена (через AutoMapper + UoW)
    /// Демонструє маппінг CreateMemberDto -> Member
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Application.DTOs.Member.MemberDto>> Create([FromBody] CreateMemberDto createMemberDto)
    {
        // FluentValidation - валідація вхідних даних
        var validationResult = await _createValidator.ValidateAsync(createMemberDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(new 
            { 
                message = "Помилки валідації",
                errors = validationResult.Errors.Select(e => new 
                { 
                    property = e.PropertyName, 
                    message = e.ErrorMessage 
                }) 
            });
        }

        // Перевірка чи існує член з таким email
        var existingMember = await _unitOfWork.Members.GetByEmailAsync(createMemberDto.Email);
        if (existingMember != null)
        {
            return Conflict(new { message = $"Член з email {createMemberDto.Email} вже існує" });
        }

        // Маппінг DTO -> Entity
        var member = _mapper.Map<Member>(createMemberDto);

        // Збереження через Unit of Work
        await _unitOfWork.Members.AddAsync(member);
        await _unitOfWork.SaveChangesAsync();

        // Маппінг Entity -> DTO для відповіді
        var memberDto = _mapper.Map<Application.DTOs.Member.MemberDto>(member);

        return CreatedAtAction(
            nameof(GetById), 
            new { id = member.Id }, 
            memberDto
        );
    }

    /// <summary>
    /// Оновити дані члена (через AutoMapper + UoW)
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Application.DTOs.Member.MemberDto>> Update(int id, [FromBody] UpdateMemberDto updateMemberDto)
    {
        if (id != updateMemberDto.Id)
        {
            return BadRequest(new { message = "ID у параметрі не співпадає з ID у тілі запиту" });
        }

        // FluentValidation - валідація вхідних даних
        var validationResult = await _updateValidator.ValidateAsync(updateMemberDto);
        if (!validationResult.IsValid)
        {
            return BadRequest(new 
            { 
                message = "Помилки валідації",
                errors = validationResult.Errors.Select(e => new 
                { 
                    property = e.PropertyName, 
                    message = e.ErrorMessage 
                }) 
            });
        }

        var existingMember = await _unitOfWork.Members.GetByIdAsync(id);
        if (existingMember == null)
        {
            return NotFound(new { message = $"Член з ID {id} не знайдений" });
        }

        try
        {
            // Оновлення властивостей існуючої сутності через AutoMapper
            _mapper.Map(updateMemberDto, existingMember);

            await _unitOfWork.Members.UpdateAsync(existingMember);
            await _unitOfWork.SaveChangesAsync();

            var memberDto = _mapper.Map<Application.DTOs.Member.MemberDto>(existingMember);
            return Ok(memberDto);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Видалити члена (через UoW)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var member = await _unitOfWork.Members.GetByIdAsync(id);
        if (member == null)
        {
            return NotFound(new { message = $"Член з ID {id} не знайдений" });
        }

        await _unitOfWork.Members.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();

        return NoContent();
    }
}
