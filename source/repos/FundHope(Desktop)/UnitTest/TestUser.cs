using Moq;
using Xunit;
using FundHopeBLL.User;
using FundHopeShared;
using FundHopeShared.BaseUser;
using FundHopeDAL.User;

namespace UserWebRelatedTests
{
    public class UserServiceTests
    {
        [Fact]
        public void AuthenticateAdminUser_ShouldReturnTrue_WhenUserExists()
        {
            var mockUserRepository = new Mock<IUserRepository>();
            var testUsername = "adminUser";
            var testPassword = "adminPassword";
            var mockUser = new AdminUser { Username = testUsername, Password = testPassword };
            mockUserRepository.Setup(repo => repo.GetUser(testUsername, testPassword)).Returns(mockUser);

            var userService = new UserService(mockUserRepository.Object);

            var result = userService.AuthenticateAdminUser(testUsername, testPassword);

            Assert.True(result);
        }

        [Fact]
        public void AuthenticateAdminUser_ShouldReturnFalse_WhenUserDoesNotExist()
        {
            var mockUserRepository = new Mock<IUserRepository>();
            var testUsername = "adminUser";
            var testPassword = "wrongPassword";
            mockUserRepository.Setup(repo => repo.GetUser(testUsername, testPassword)).Returns((BaseUser)null);

            var userService = new UserService(mockUserRepository.Object);

            var result = userService.AuthenticateAdminUser(testUsername, testPassword);

            Assert.False(result);
        }

        [Fact]
        public void AuthenticateUser_ShouldReturnTrue_WhenRegularUserLogsIn()
        {
            var mockUserRepository = new Mock<IUserRepository>();
            var testUsername = "regularUser";
            var testPassword = "userPassword";
            var mockUser = new RegularUser { Username = testUsername, Password = testPassword };
            mockUserRepository.Setup(repo => repo.GetUser(testUsername, testPassword)).Returns(mockUser);

            var userService = new UserService(mockUserRepository.Object);

            var result = userService.AuthenticateUser(testUsername, testPassword);

            Assert.True(result);
        }

        [Fact]
        public void AuthenticateUser_ShouldReturnFalse_WhenUserIsNotRegularUser()
        {
            var mockUserRepository = new Mock<IUserRepository>();
            var testUsername = "adminUser";
            var testPassword = "adminPassword";
            var mockUser = new AdminUser { Username = testUsername, Password = testPassword };
            mockUserRepository.Setup(repo => repo.GetUser(testUsername, testPassword)).Returns(mockUser);

            var userService = new UserService(mockUserRepository.Object);

            var result = userService.AuthenticateUser(testUsername, testPassword);

            Assert.False(result);
        }

        [Fact]
        public void AuthenticateUser_ShouldReturnFalse_WhenUserDoesNotExist()
        {
            var mockUserRepository = new Mock<IUserRepository>();
            var testUsername = "nonExistentUser";
            var testPassword = "password";
            mockUserRepository.Setup(repo => repo.GetUser(testUsername, testPassword)).Returns((BaseUser)null);

            var userService = new UserService(mockUserRepository.Object);

            var result = userService.AuthenticateUser(testUsername, testPassword);

            Assert.False(result);
        }
    }
}