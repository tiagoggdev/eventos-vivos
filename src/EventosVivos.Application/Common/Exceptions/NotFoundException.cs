namespace EventosVivos.Application.Common.Exceptions;

public class NotFoundException(string name, object key)
    : Exception($"Entidad \"{name}\" ({key}) no encontrada.");
