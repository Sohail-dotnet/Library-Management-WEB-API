using LibraryManagement.Models;
using System.Text.Json;
namespace LibraryManagement.Services
{
    public class MemberService
    {
        private readonly string _memberPath;

        private List<Member> _members;

        public MemberService(IConfiguration config)
        {
            _memberPath = config["Paths:MemberPath"];
            _members = File.Exists(_memberPath)
                ? JsonSerializer.Deserialize<List<Member>>(File.ReadAllText(_memberPath)) ?? new List<Member>()
                : new List<Member>();
        }

        public string RegisterMember(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                return "Name and email cannot be empty.";
            }
            if (_members.Any(m => m.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                return "A member with this email already exists.";
            }
            int newId = _members.Count > 0 ? _members.Max(m => m.MemberId) + 1 : 101;
            var newMember = new Member
            {
                MemberId = newId,
                Name = name,
                Email = email
            };
            _members.Add(newMember);
            SaveMembers();
            return $"Member {newMember.Name} registered successfully with ID: {newId}";
        }

        private void SaveMembers()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(_memberPath, JsonSerializer.Serialize(_members, options));
        }
        public List<Member> GetAllMembers() => _members;
        public Member? GetMemberById(int id) => _members.FirstOrDefault(m => m.MemberId == id);

        public bool DeleteMember(int id)
        {
            var member = GetMemberById(id);
            if (member == null)
            {
                return false;
            }
            _members.Remove(member);
            SaveMembers();
            return true;
        }
    }
}
