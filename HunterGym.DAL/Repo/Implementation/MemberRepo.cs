using HunterGym.DAL.DB;
using HunterGym.DAL.Entities;
using HunterGym.DAL.Repo.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.ComponentModel;
using LicenseContext = OfficeOpenXml.LicenseContext;

namespace HunterGym.DAL.Repo.Implementation
{
    public class MemberRepo : IMemberRepo
    {
        private readonly ApplicationDBcontext _DBcontext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MemberRepo(ApplicationDBcontext context, IHttpContextAccessor httpContextAccessor)
        {
            _DBcontext = context;
            _httpContextAccessor = httpContextAccessor;
        }
        private string GetCurrentUser()
        {
            return _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "System";
        }
        //  add method
        public async Task<bool> AddAsync(Member member)
        {
            try
            {
                member.AddedAt = DateTime.Now;
                member.AddedBy = GetCurrentUser();

                await _DBcontext.members.AddAsync(member);
                await _DBcontext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding Member: {ex.Message}");
                return false;
            }
        }


        //  delete method
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {

                var user = await _DBcontext.members.FindAsync(id);
                if (user != null)
                {
                    user.IsActive = false;
                    await _DBcontext.SaveChangesAsync();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                // Log the error (replace with proper logging in production)
                Console.WriteLine($"Error deleting Member: {ex.Message}");
                return false;  // Return false if an exception occurred
            }
        }

        //  get all method
        public async Task<List<Member>> GetAllAsync()
        {
            try
            {
                return await _DBcontext.members
                    .OrderByDescending(m => m.EndDate) // Active members first
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching Members: {ex.Message}");
                return new List<Member>();
            }
        }


        //  get by ID method
        public async Task<Member> GetByIdAsync(int id)
        {
            try
            {
                return await _DBcontext.members
            .FirstOrDefaultAsync(d => d.Id == id );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching member by ID: {ex.Message}");
                return null;
            }
        }




        //  update method
        public async Task<bool> UpdateAsync(Member member)
        {
            try
            {
                var existingMember = await _DBcontext.members
                    .FirstOrDefaultAsync(p => p.Id == member.Id);

                if (existingMember == null)
                    return false;

                // Update props
                existingMember.Phone = member.Phone;
                existingMember.Email = member.Email;
                existingMember.EndDate = member.EndDate;
                existingMember.IsActive = member.IsActive;
                existingMember.Price = member.Price;
                existingMember.Notes = member.Notes;
                existingMember.SubscriptionType = member.SubscriptionType;
                existingMember.Name = member.Name;

                // Track audit info
                existingMember.UpdatedAt = DateTime.Now;
                existingMember.UpdatedBy = GetCurrentUser();

                await _DBcontext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating members: {ex.Message}");
                return false;
            }
        }


        public async Task<int> DeactivateExpiredMembersAsync()
        {
            try
            {
                var today = DateTime.Today;

                // Get all members where EndDate has passed and still active
                var membersToDeactivate = await _DBcontext.members
                    .Where(m => m.EndDate < today && m.IsActive)
                    .ToListAsync();

                // Mark them as inactive
                foreach (var member in membersToDeactivate)
                {
                    member.IsActive = false;
                }

                // Save changes
                return await _DBcontext.SaveChangesAsync(); // returns number of records updated
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deactivating expired members: {ex.Message}");
                return 0;
            }
        }

        [Obsolete]
        public async Task<bool> ImportMembersFromExcelAsync(Stream stream)
        {
            try
            {
                // Set the EPPlus license context (new syntax for EPPlus 8+)
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet == null || worksheet.Dimension == null)
                    throw new Exception("No worksheet found or worksheet is empty.");

                var rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) // Skip header row
                {
                    var name = worksheet.Cells[row, 1].Text.Trim();
                    var phone = worksheet.Cells[row, 2].Text.Trim();
                    var email = worksheet.Cells[row, 3].Text.Trim();
                    var joinDateText = worksheet.Cells[row, 4].Text.Trim();
                    var endDateText = worksheet.Cells[row, 5].Text.Trim();
                    var priceText = worksheet.Cells[row, 6].Text.Trim();
                    var subscriptionType = worksheet.Cells[row, 7].Text.Trim();
                    var isActiveText = worksheet.Cells[row, 8].Text.Trim();
                    var notes = worksheet.Cells[row, 9].Text.Trim();

                    // Validate mandatory fields
                    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone) ||
                        string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(joinDateText))
                    {
                        Console.WriteLine($"Skipping row {row}: Missing mandatory fields.");
                        continue;
                    }

                    // Try parsing
                    bool joinDateParsed = DateTime.TryParse(joinDateText, out DateTime joinDate);
                    bool endDateParsed = DateTime.TryParse(endDateText, out DateTime endDate);
                    bool priceParsed = decimal.TryParse(priceText, out decimal price);

                    // Handle active status
                    bool isActive = true; // Default to active
                    if (!string.IsNullOrWhiteSpace(isActiveText))
                    {
                        isActive = isActiveText.Equals("Yes", StringComparison.OrdinalIgnoreCase) ||
                                  isActiveText.Equals("True", StringComparison.OrdinalIgnoreCase) ||
                                  isActiveText.Equals("1", StringComparison.OrdinalIgnoreCase);
                    }

                    if (!joinDateParsed || !priceParsed)
                    {
                        Console.WriteLine($"Skipping row {row}: Invalid data format.");
                        continue;
                    }

                    // Handle subscription type
                    Member.SubscriptionTypeEnum subscriptionTypeEnum = Member.SubscriptionTypeEnum.Gym;
                    if (!string.IsNullOrWhiteSpace(subscriptionType))
                    {
                        if (Enum.TryParse<Member.SubscriptionTypeEnum>(subscriptionType, true, out var parsedSubscription))
                        {
                            subscriptionTypeEnum = parsedSubscription;
                        }
                    }

                    var member = new Member
                    {
                        Name = name,
                        Phone = phone,
                        Email = email,
                        JoinDate = joinDate,
                        EndDate = endDateParsed ? endDate : (DateTime?)null,
                        Price = (double)price,
                        SubscriptionType = subscriptionTypeEnum,
                        IsActive = isActive,
                        Notes = notes
                    };

                    // Save to DB
                    await AddAsync(member);

                    Console.WriteLine($"Imported member '{name}' successfully.");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error importing members: {ex.Message}");
                return false;
            }
        }


    }
}

