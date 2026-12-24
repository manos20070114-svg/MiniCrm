using MiniCrm.Domain.Entities;

namespace MiniCrm.Tests.Domain
{
    public class ContactTests
    {
        [Fact]
        public void Constructor_WithValidData_SetsPropertiesAndNewId()
        {
            var contact = new Contact("Maria", "Papadopoulou", "maria@test.gr", "6900000000");

            Assert.NotEqual(Guid.Empty, contact.Id);
            Assert.Equal("Maria", contact.FirstName);
            Assert.Equal("maria@test.gr", contact.Email);
            Assert.Equal("6900000000", contact.PhoneNumber);
        }

        [Theory]
        [InlineData("", "Papadopoulou", "maria@test.gr")]
        [InlineData("Maria", " ", "maria@test.gr")]
        [InlineData("Maria", "Papadopoulou", "")]
        public void Constructor_WithMissingRequiredField_ThrowsArgumentException(string first, string last, string email)
        {
            Assert.Throws<ArgumentException>(() => new Contact(first, last, email, null));
        }

        [Fact]
        public void Update_ChangesFields_ButKeepsTheSameId()
        {
            var contact = new Contact("Maria", "Papadopoulou", "maria@test.gr", null);
            var id = contact.Id;

            contact.Update("Maria", "Nikolaou", "maria.n@test.gr", "6911111111");

            Assert.Equal(id, contact.Id);
            Assert.Equal("Nikolaou", contact.LastName);
            Assert.Equal("maria.n@test.gr", contact.Email);
        }

        [Fact]
        public void Update_WithEmptyEmail_ThrowsArgumentException()
        {
            var contact = new Contact("Maria", "Papadopoulou", "maria@test.gr", null);

            Assert.Throws<ArgumentException>(() => contact.Update("Maria", "Papadopoulou", "", null));
        }
    }
}
