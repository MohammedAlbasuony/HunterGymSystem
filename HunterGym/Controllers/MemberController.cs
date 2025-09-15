using HunterGym.BLL.Service.Abstraction;
using HunterGym.BLL.ViewModels.MemberVM;
using HunterGym.DAL.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HunterGym.PLL.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index()
        {
            return RedirectToAction(nameof(GetAllMembers));
        }

        public async Task<IActionResult> GetAllMembers()
        {
            await _memberService.DeactivateExpiredMembersAsync();
            var result = await _memberService.GetAllAsync();
            return View(result);
        }

        public async Task<IActionResult> GetMemberById(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            if (member == null) return NotFound();

            return View(member);
        }

        [HttpGet]
        public IActionResult AddMember()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddMember(CreateMemberVM memberVM)
        {
            if (ModelState.IsValid)
            {
                var result = await _memberService.AddAsync(memberVM);
                if (result)
                {
                    TempData["Success"] = "Member added successfully!";
                    return RedirectToAction(nameof(GetAllMembers));
                }
                ModelState.AddModelError("", "Unable to add member. Please try again.");
            }
            return View(memberVM);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateMember(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            if (member == null) return NotFound();

            var updateVM = new UpdateMemberVM
            {
                Id = member.Id,
                Name = member.Name,
                Phone = member.Phone,
                Email = member.Email,
                JoinDate = member.JoinDate,
                EndDate = member.EndDate,
                IsActive = member.IsActive,
                Price = member.Price,
                Notes = member.Notes,
                SubscriptionType = Enum.TryParse<Member.SubscriptionTypeEnum>(
                    member.SubscriptionType, out var subscriptionType)
                    ? subscriptionType
                    : Member.SubscriptionTypeEnum.Gym
            };

            return View(updateVM);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateMember(UpdateMemberVM memberVM)
        {
            if (ModelState.IsValid)
            {
                await _memberService.UpdateAsync(memberVM);
                TempData["Success"] = "Member updated successfully!";
                return RedirectToAction(nameof(GetAllMembers));
            }
            return View(memberVM);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMember(int id)
        {
            await _memberService.DeleteAsync(id);
            TempData["Success"] = "Member deleted successfully!";
            return RedirectToAction(nameof(GetAllMembers));
        }

        [HttpPost]
        public async Task<IActionResult> ImportMembers(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please select a file to import.";
                return RedirectToAction(nameof(Index));
            }

            if (!Path.GetExtension(file.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Please upload an Excel file (.xlsx).";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;

                var result = await _memberService.ImportMembersFromExcelAsync(stream);

                if (result)
                {
                    TempData["Success"] = "Members imported successfully!";
                }
                else
                {
                    TempData["Error"] = "Failed to import some members. Please check the file format.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error importing members: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
