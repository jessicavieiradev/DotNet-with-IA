using DotNetIA.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotNetIA.API.Controllers
{
    [ApiController]
    [Route("ai")]
    public class GenerativeAIController : ControllerBase
    {
        private readonly ChatService _chatService;
        private readonly RecipeService _recipeService;
        private readonly ImageService _imageService;

        public GenerativeAIController(ChatService chatService, RecipeService recipeService, ImageService imageService)
        {
            _chatService = chatService;
            _recipeService = recipeService;
            _imageService = imageService;
        }

        [HttpGet("ask-ai")]
        public async Task<IActionResult> AskAI([FromQuery] string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return BadRequest("Prompt cannot be empty");
            }
            var response = await _chatService.AskSimpleQuestionAsync(prompt);
            return Ok(response);
        }

        [HttpGet("ask-ai-options")]
        public async Task<IActionResult> AskAIWithOptions([FromQuery] string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return BadRequest("Prompt cannot be empty");
            }
            var response = await _chatService.AskWithSystemPromptAsync(prompt);
            return Ok(response);
        }

        [HttpGet("generate-recipe")]
        public async Task<IActionResult> GenerateRecipe(
            [FromQuery] string ingredients,
            [FromQuery] string cuisine = "any",
            [FromQuery] string dietaryRestrictions = "none"
        )
        {
            if (string.IsNullOrWhiteSpace(ingredients))
            {
                return BadRequest("Ingredients cannot be empty");
            }
            var recipe = await _recipeService.GenerateRecipe(ingredients, cuisine, dietaryRestrictions);
            return Ok(recipe);
        }

        [HttpGet("generate-image")]
        public async Task<IActionResult> GenerateImage(
            [FromQuery] string prompt
        )
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return BadRequest("Prompt cannot be empty");
            }
            var imageUrls = await _imageService.GenerateImageAsync(prompt);
            return Ok(imageUrls);
        }
    }
}
