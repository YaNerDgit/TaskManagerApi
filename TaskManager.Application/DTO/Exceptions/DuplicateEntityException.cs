namespace TaskManager.Application.DTO.Exceptions;

public class DuplicateEntityException(string? message = null) : Exception(message)
{
    
}