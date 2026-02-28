using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using PhotoBooths.Controllers;

namespace PhotoBooths.Tests.Controllers
{
    public class BaseControllerTests
    {
        private class TestController : BaseController
        {
            public void TriggerOnActionExecuting(ActionExecutingContext context)
            {
                OnActionExecuting(context);
            }
        }

        private ActionExecutingContext CreateActionExecutingContext(ModelStateDictionary modelState)
        {
            var actionContext = new ActionContext(
                new Microsoft.AspNetCore.Http.DefaultHttpContext(),
                new Microsoft.AspNetCore.Routing.RouteData(),
                new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor(),
                modelState
            );

            return new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>(),
                new TestController()
            );
        }

        [Fact]
        public void OnActionExecuting_ValidModelState_DoesNotThrow()
        {
            var controller = new TestController();
            var modelState = new ModelStateDictionary();
            var context = CreateActionExecutingContext(modelState);

            var exception = Record.Exception(() => controller.TriggerOnActionExecuting(context));

            Assert.Null(exception);
        }

        [Fact]
        public void OnActionExecuting_InvalidModelState_ThrowsArgumentException()
        {
            var controller = new TestController();
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("Email", "Email is required");

            controller.ModelState.Merge(modelState);
            var context = CreateActionExecutingContext(controller.ModelState);

            var exception = Assert.Throws<ArgumentException>(() => controller.TriggerOnActionExecuting(context));

            Assert.Contains("Email is required", exception.Message);
        }

        [Fact]
        public void OnActionExecuting_MultipleModelErrors_ThrowsArgumentExceptionWithAllErrors()
        {
            var controller = new TestController();
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("Email", "Email is required");
            modelState.AddModelError("Password", "Password is required");

            controller.ModelState.Merge(modelState);
            var context = CreateActionExecutingContext(controller.ModelState);

            var exception = Assert.Throws<ArgumentException>(() => controller.TriggerOnActionExecuting(context));

            Assert.Contains("Email is required", exception.Message);
            Assert.Contains("Password is required", exception.Message);
        }

        [Fact]
        public void OnActionExecuting_ModelErrorWithEmptyMessage_ThrowsArgumentException()
        {
            var controller = new TestController();
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("Field", "");

            controller.ModelState.Merge(modelState);
            var context = CreateActionExecutingContext(controller.ModelState);

            var exception = Assert.Throws<ArgumentException>(() => controller.TriggerOnActionExecuting(context));

            Assert.NotNull(exception);
        }

        [Fact]
        public void OnActionExecuting_MultipleErrorsForSameField_IncludesAllErrors()
        {
            var controller = new TestController();
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("Email", "Email is required");
            modelState.AddModelError("Email", "Email format is invalid");

            controller.ModelState.Merge(modelState);
            var context = CreateActionExecutingContext(controller.ModelState);

            var exception = Assert.Throws<ArgumentException>(() => controller.TriggerOnActionExecuting(context));

            Assert.Contains("Email is required", exception.Message);
            Assert.Contains("Email format is invalid", exception.Message);
        }

        [Fact]
        public void OnActionExecuting_ErrorsJoinedWithComma_FormatsCorrectly()
        {
            var controller = new TestController();
            var modelState = new ModelStateDictionary();
            modelState.AddModelError("Field1", "Error 1");
            modelState.AddModelError("Field2", "Error 2");

            controller.ModelState.Merge(modelState);
            var context = CreateActionExecutingContext(controller.ModelState);

            var exception = Assert.Throws<ArgumentException>(() => controller.TriggerOnActionExecuting(context));

            Assert.Contains(",", exception.Message);
            Assert.Contains("Error 1", exception.Message);
            Assert.Contains("Error 2", exception.Message);
        }
    }
}
