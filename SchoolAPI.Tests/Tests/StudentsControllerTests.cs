using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SchoolAPI.Controllers;
using SchoolAPI.DAL;
using SchoolAPI.Models;
using Xunit;

namespace SchoolAPI.Tests
{
    public class StudentsControllerTests
    {
        private readonly Mock<IStudentRepository> _mockRepo;
        private readonly StudentsController _controller;

        public StudentsControllerTests()
        {
            _mockRepo = new Mock<IStudentRepository>();
            _controller = new StudentsController(_mockRepo.Object);
        }

        // Test 1: GetAll returns list of students
        [Fact]
        public async Task GetAll_ReturnsOkWithStudentList()
        {
            // Arrange
            var students = new List<Student>
            {
                new() { StudentId = 1, Name = "Alice", Email = "a@a.com", Course = "Math" },
                new() { StudentId = 2, Name = "Bob",   Email = "b@b.com", Course = "Science" }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(students);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsAssignableFrom<IEnumerable<Student>>(ok.Value);
            Assert.Equal(2, ((List<Student>)returned).Count);
        }

        // Test 2: GetById with valid ID returns student
        [Fact]
        public async Task GetById_ValidId_ReturnsOkWithStudent()
        {
            // Arrange
            var student = new Student { StudentId = 1, Name = "Alice", Email = "a@a.com", Course = "Math" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(student);

            // Act
            var result = await _controller.GetById(1);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(student, ok.Value);
        }

        // Test 3: GetById with invalid ID returns BadRequest
        [Fact]
        public async Task GetById_InvalidId_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.GetById(-1);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        // Test 4: GetById with non-existent ID returns NotFound
        [Fact]
        public async Task GetById_NotFound_ReturnsNotFound()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Student?)null);

            // Act
            var result = await _controller.GetById(99);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        // Test 5: Create with valid student returns CreatedAtAction
        [Fact]
        public async Task Create_ValidStudent_ReturnsCreatedAtAction()
        {
            // Arrange
            var student = new Student { Name = "Carol", Email = "c@c.com", Course = "Art" };
            _mockRepo.Setup(r => r.CreateAsync(student)).ReturnsAsync(3);

            // Act
            var result = await _controller.Create(student);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(3, ((Student)created.Value!).StudentId);
        }

        // Test 6: Create with empty name returns BadRequest
        [Fact]
        public async Task Create_EmptyName_ReturnsBadRequest()
        {
            // Arrange
            var student = new Student { Name = "", Email = "d@d.com", Course = "PE" };

            // Act
            var result = await _controller.Create(student);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        // Test 7: Update with mismatched IDs returns BadRequest
        [Fact]
        public async Task Update_IdMismatch_ReturnsBadRequest()
        {
            // Arrange
            var student = new Student { StudentId = 5, Name = "Eve", Email = "e@e.com", Course = "Bio" };

            // Act
            var result = await _controller.Update(99, student);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
        }

        // Test 8: Delete existing student returns NoContent
        [Fact]
        public async Task Delete_ExistingId_ReturnsNoContent()
        {
            // Arrange
            _mockRepo.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

            // Act
            var result = await _controller.Delete(1);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }
    }
}