using Microsoft.VisualStudio.TestTools.UnitTesting;
using JWTWebAPI.Common; // Your namespace for Result
using JWTWebAPI.Models; // For ErrorResponse if used directly in tests here

namespace JWTWebAPI.Tests.Common
{
    [TestClass]
    public class ResultTests
    {
        [TestMethod]
        public void Result_Ok_ShouldBeSuccess()
        {
            // Arrange
            var successValue = "TestValue";

            // Act
            var result = Result.Ok<string, string>(successValue); // Using string for error type for simplicity

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(result.IsFailure);
            Assert.AreEqual(successValue, result.Value);
            Assert.AreEqual(default(string), result.Error);
        }

        [TestMethod]
        public void Result_Fail_ShouldBeFailure()
        {
            // Arrange
            var errorValue = "TestError";

            // Act
            var result = Result.Fail<string, string>(errorValue); // Using string for value type for simplicity

            // Assert
            Assert.IsFalse(result.IsSuccess);
            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(default(string), result.Value);
            Assert.AreEqual(errorValue, result.Error);
        }

        [TestMethod]
        public void Result_Ok_ImplicitConversion_ShouldBeSuccess()
        {
            // Arrange
            var successValue = "TestValue";

            // Act
            Result<string, string> result = successValue; // Implicit conversion from TValue

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(result.IsFailure);
            Assert.AreEqual(successValue, result.Value);
            Assert.AreEqual(default(string), result.Error);
        }

        [TestMethod]
        public void Result_Fail_ImplicitConversion_ShouldBeFailure()
        {
            // Arrange
            var errorValue = "TestError";

            // Act
            Result<string, string> result = errorValue; // Implicit conversion from TError

            // Assert
            Assert.IsFalse(result.IsSuccess);
            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(default(string), result.Value);
            Assert.AreEqual(errorValue, result.Error);
        }

        [TestMethod]
        public void Result_Ok_Unit_ShouldBeSuccess()
        {
            // Arrange & Act
            var result = Result.Ok(); // Uses Result.Ok() which returns Result<Unit, string>

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.IsFalse(result.IsFailure);
            Assert.AreEqual(Unit.Value, result.Value);
            Assert.AreEqual(default(string), result.Error);
        }

        [TestMethod]
        public void Result_Fail_StringError_ShouldBeFailure()
        {
            // Arrange
            var errorMessage = "Something went wrong";

            // Act
            var result = Result.Fail<Unit>(errorMessage); // Uses Result.Fail<TValue>(string error)

            // Assert
            Assert.IsFalse(result.IsSuccess);
            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(default(Unit), result.Value);
            Assert.AreEqual(errorMessage, result.Error);
        }

        [TestMethod]
        public void Unit_Equality_ShouldBeCorrect()
        {
            // Assert
            Assert.AreEqual(Unit.Value, new Unit());
            Assert.IsTrue(Unit.Value == new Unit());
            Assert.IsFalse(Unit.Value != new Unit());
            Assert.AreEqual(0, Unit.Value.GetHashCode());
            Assert.AreEqual("()", Unit.Value.ToString());
        }
    }
}
