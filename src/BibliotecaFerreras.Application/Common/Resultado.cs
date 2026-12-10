namespace BibliotecaFerreras.Application.Common;

/// <summary>
/// Resultado de una operación de negocio sin usar excepciones para el flujo
/// normal. Así un error de validación (autor inexistente, préstamo no encontrado)
/// se convierte en un 400/404 limpio en vez de un 500.
/// </summary>
public class Resultado
{
    public bool Correcto { get; }
    public string? Error { get; }
    public int CodigoHttp { get; }

    protected Resultado(bool correcto, string? error, int codigoHttp)
    {
        Correcto = correcto;
        Error = error;
        CodigoHttp = codigoHttp;
    }

    public static Resultado Ok() => new(true, null, 200);
    public static Resultado Creado() => new(true, null, 201);
    public static Resultado Fallo(string error, int codigoHttp) => new(false, error, codigoHttp);
}

public class Resultado<T> : Resultado
{
    public T? Valor { get; }

    private Resultado(bool correcto, T? valor, string? error, int codigoHttp)
        : base(correcto, error, codigoHttp)
    {
        Valor = valor;
    }

    public static Resultado<T> Ok(T valor) => new(true, valor, null, 200);
    public static Resultado<T> Creado(T valor) => new(true, valor, null, 201);
    public new static Resultado<T> Fallo(string error, int codigoHttp) =>
        new(false, default, error, codigoHttp);
}
