using System.ComponentModel.DataAnnotations;

namespace Skinet.Api.DTOs;

public record ProductWorkflowUpdateDto(
    [Required] string WorkflowStatus
);
