using FundHopeDAL.User;
using FundHopeShared.BaseUser;
using FundHopeShared.Role;
using Moq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data;
using FundHopeBLL.User;
using FundHopeShared;

namespace Test
{
    [TestClass]
    public class UserRepositoryTests
    {
        private Mock<IUserRepository> _mockRepo;
        private UserService _userService;

        [TestInitialize]
        public void Setup()
        {
            _mockRepo = new Mock<IUserRepository>();
            _userService = new UserService(_mockRepo.Object);
        }

        [TestMethod]
        public void GetUser_InvalidPassword_ReturnsNull()
        {
            // Arrange
            var storedUser = new RegularUser
            {
                Id = 1,
                Username = "TestUser",
                Password = BCrypt.Net.BCrypt.HashPassword("test123"),
                Email = "test@example.com",
                CreatedAt = DateTime.Now
            };
            _mockRepo.Setup(repo => repo.GetUser("TestUser", "wrongpassword")).Returns((BaseUser)null);

            // Act
            var result = _userService.AuthenticateUser("TestUser", "wrongpassword");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void InsertUser_ValidInput_ReturnsTrue()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.InsertUser("NewUser", "password123", "new@example.com", It.IsAny<RegularRole>()))
                     .Returns(true);

            // Act
            var result = _userService.RegisterUser("NewUser", "password123", "new@example.com");

            // Assert
            Assert.IsTrue(result);
            _mockRepo.Verify(repo => repo.InsertUser("NewUser", "password123", "new@example.com", It.IsAny<RegularRole>()), Times.Once);
        }

        [TestMethod]
        public void InsertUser_DuplicateUser_ReturnsFalse()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetUser("ExistingUser", It.IsAny<string>())).Returns(new RegularUser());
            _mockRepo.Setup(repo => repo.InsertUser(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<UserRole>())).Returns(false);

            // Act
            var result = _userService.RegisterUser("ExistingUser", "password123", "existing@example.com");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetAllRegularUsers_ReturnsDataTable()
        {
            // Arrange
            var dataTable = new DataTable();
            dataTable.Columns.Add("UserID");
            dataTable.Columns.Add("Username");
            dataTable.Columns.Add("Email");
            dataTable.Columns.Add("CreatedAt");
            dataTable.Rows.Add(1, "User1", "user1@example.com", DateTime.Now);
            dataTable.Rows.Add(2, "User2", "user2@example.com", DateTime.Now);

            _mockRepo.Setup(repo => repo.GetAllRegularUsers()).Returns(dataTable);

            // Act
            var result = _userService.GetAllRegularUsers();

            // Assert
            Assert.AreEqual(2, result.Rows.Count);
            Assert.AreEqual("User1", result.Rows[0]["Username"]);
        }

        [TestMethod]
        public void DeleteRegularUser_ValidInput_DeletesUser()
        {
            // Arrange
            LoggedInUser.UserID = 1; // Mock a logged-in admin
            _mockRepo.Setup(repo => repo.DeleteRegularUser(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()));

            // Act
            _userService.DeleteRegularUser(2, "User no longer active");

            // Assert
            _mockRepo.Verify(repo => repo.DeleteRegularUser(2, "User no longer active", 1), Times.Once);
        }

        [TestMethod]
        public void UpdateRegularUser_ValidInput_UpdatesUser()
        {
            // Arrange
            var user = new RegularUser
            {
                Id = 1,
                Username = "UpdatedUser",
                Email = "updated@example.com"
            };
            _mockRepo.Setup(repo => repo.UpdateRegularUser(user)).Returns(true);

            // Act
            var result = _userService.UpdateRegularUser(user);

            // Assert
            Assert.IsTrue(result);
            _mockRepo.Verify(repo => repo.UpdateRegularUser(It.Is<RegularUser>(u => u.Id == 1 && u.Username == "UpdatedUser" && u.Email == "updated@example.com")), Times.Once);
        }

        [TestMethod]
        public void GetUsernameById_ValidId_ReturnsUsername()
        {
            // Arrange
            _mockRepo.Setup(repo => repo.GetUsernameById(1)).Returns("TestUser");

            // Act
            var result = _userService.GetUsernameById(1);

            // Assert
            Assert.AreEqual("TestUser", result);
        }


    }
}
