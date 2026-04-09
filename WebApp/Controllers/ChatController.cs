using ApplicationLayer.Chat.Delete;
using ApplicationLayer.Chat.Get;
using ApplicationLayer.Chat.Send;
using ApplicationLayer.Files;
using Domain.Utils;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Authorize]
[Route("chat")]
public sealed class ChatController(
    IMediator mediator,
    IFileStorage fileStorage
) : ControllerBase
{
    public sealed class SendMessageFormRequest
    {
        [FromForm(Name = "chatId")] public Guid ChatId { get; set; }
        [FromForm(Name = "text")] public string Text { get; set; } = string.Empty;
        [FromForm(Name = "files")] public List<IFormFile> Files { get; set; } = [];
    }

    [HttpPost("send")]
    [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)]
    public async Task<IActionResult> SendMessage([FromForm] SendMessageFormRequest body, CancellationToken ct)
    {
        if (body is null)
            return BadRequest(new { error = "Body is required." });
        List<SendMessageAttachmentDto> attachments = [];
        foreach (IFormFile formFile in body.Files)
        {
            if (formFile.Length <= 0)
                return BadRequest(new { error = $"Файл '{formFile.FileName}' пуст." });
            await using Stream stream = formFile.OpenReadStream();
            StoredFile stored = await fileStorage.SaveAsync(
                stream,
                formFile.FileName,
                formFile.ContentType ?? "application/octet-stream",
                ct);
            attachments.Add(new SendMessageAttachmentDto(
                Type: stored.Kind == StoredFileKind.Image ? "image" : "file",
                Src: stored.Src,
                Size: checked((int)stored.Size)
            ));
        }

        Result<SendMessageResultDto> result = await mediator.Send(
            new SendMessageCommand(
                body.ChatId,
                body.Text ?? string.Empty,
                attachments.Count == 0 ? null : attachments),
            ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }

    public sealed record GetMessagesRequest(Guid ChatId, int Limit = 50, int Skip = 0);

    [HttpPost("get")]
    public async Task<IActionResult> GetMessages([FromBody] GetMessagesRequest body, CancellationToken ct)
    {
        Result<GetChatMessagesResultDto> result = await mediator.Send(
            new GetChatMessagesQuery(body.ChatId, body.Limit, body.Skip),
            ct);
        if (result.IsSuccess)
            return Ok(result.Value);
        return BadRequest(new { error = result.Error });
    }

    public sealed record DeleteMessageRequest(Guid MessageId);

    [HttpPost("deleteMessage")]
    public async Task<IActionResult> DeleteMessage([FromBody] DeleteMessageRequest body, CancellationToken ct)
    {
        Result result = await mediator.Send(new DeleteMessageCommand(body.MessageId), ct);
        if (result.IsSuccess)
            return Ok();
        return BadRequest(new { error = result.Error });
    }
}