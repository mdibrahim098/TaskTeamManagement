using FluentAssertions;
using TaskTeamManagement.Application.DTOs;
using TaskTeamManagement.Application.Validation;
using Xunit;

namespace TaskTeamManagement.Tests
{
    public class ValidationTests
    {
        [Fact]
        public void CreateTaskRequest_Should_Fail_When_Title_Empty()
        {
            var validator = new CreateTaskRequestValidator();
            var req = new CreateTaskRequest("", null, null, Guid.Empty, null);
            var result = validator.Validate(req);
            result.IsValid.Should().BeFalse();
        }

        [Fact]
        public void CreateTaskRequest_Should_Pass_With_Valid_Data()
        {
            var validator = new CreateTaskRequestValidator();
            var req = new CreateTaskRequest("Title", "Desc", null, Guid.NewGuid(), DateTime.UtcNow);
            var result = validator.Validate(req);
            result.IsValid.Should().BeTrue();
        }
    }
}
