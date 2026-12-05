using System.Runtime.CompilerServices;

namespace Keryx;

/// <summary>
///     The result of a request that can succeed with a <typeparamref name="TResult" /> or fail in 1 way.
/// </summary>
/// <remarks>
///     <para>
///         A C# union, so it supports union conversions and exhaustive pattern matching where the compiler does. It can always be
///         created with a constructor and read with <c>TryGetValue</c> or <see cref="Value" />. The case types should be distinct.
///     </para>
///     <para>
///         For a request that responds with a <c>Kesult</c>, <c>Send</c> returns the <typeparamref name="TResult" /> and throws for a
///         failure, and <c>SendFull</c> returns the <c>Kesult</c>. When <typeparamref name="TResult" /> is
///         <see cref="IAsyncEnumerable{T}" /> it is a stream request: <c>Stream</c> yields the items and throws for a failure.
///     </para>
/// </remarks>
/// <typeparam name="TResult">The type of a success.</typeparam>
/// <typeparam name="T1">The type of a failure.</typeparam>
[Union]
public readonly record struct Kesult<TResult, T1> : IUnion
{
    /// <summary>Creates a result that holds a success.</summary>
    /// <param name="value">The success.</param>
    public Kesult(TResult value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T1 value) => Value = value;

    /// <summary>What the result holds: one of its cases, or <see langword="null" /> for a default result.</summary>
    public object? Value { get; }

    /// <summary>Whether the result holds a value.</summary>
    public bool HasValue => Value is not null;

    /// <summary>Gets the value when the result holds a <c>TResult</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out TResult value)
    {
        if (Value is TResult held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T1</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T1 value)
    {
        if (Value is T1 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>A result that holds the success. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The success.</param>
    public static implicit operator Kesult<TResult, T1>(TResult value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1>(T1 value) => new(value);
}

/// <summary>
///     The result of a request that can succeed with a <typeparamref name="TResult" /> or fail in 2 ways.
/// </summary>
/// <remarks>
///     <para>
///         A C# union, so it supports union conversions and exhaustive pattern matching where the compiler does. It can always be
///         created with a constructor and read with <c>TryGetValue</c> or <see cref="Value" />. The case types should be distinct.
///     </para>
///     <para>
///         For a request that responds with a <c>Kesult</c>, <c>Send</c> returns the <typeparamref name="TResult" /> and throws for a
///         failure, and <c>SendFull</c> returns the <c>Kesult</c>. When <typeparamref name="TResult" /> is
///         <see cref="IAsyncEnumerable{T}" /> it is a stream request: <c>Stream</c> yields the items and throws for a failure.
///     </para>
/// </remarks>
/// <typeparam name="TResult">The type of a success.</typeparam>
/// <typeparam name="T1">The type of a failure.</typeparam>
/// <typeparam name="T2">The type of a failure.</typeparam>
[Union]
public readonly record struct Kesult<TResult, T1, T2> : IUnion
{
    /// <summary>Creates a result that holds a success.</summary>
    /// <param name="value">The success.</param>
    public Kesult(TResult value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T1 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T2 value) => Value = value;

    /// <summary>What the result holds: one of its cases, or <see langword="null" /> for a default result.</summary>
    public object? Value { get; }

    /// <summary>Whether the result holds a value.</summary>
    public bool HasValue => Value is not null;

    /// <summary>Gets the value when the result holds a <c>TResult</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out TResult value)
    {
        if (Value is TResult held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T1</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T1 value)
    {
        if (Value is T1 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T2</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T2 value)
    {
        if (Value is T2 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>A result that holds the success. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The success.</param>
    public static implicit operator Kesult<TResult, T1, T2>(TResult value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2>(T1 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2>(T2 value) => new(value);
}

/// <summary>
///     The result of a request that can succeed with a <typeparamref name="TResult" /> or fail in 3 ways.
/// </summary>
/// <remarks>
///     <para>
///         A C# union, so it supports union conversions and exhaustive pattern matching where the compiler does. It can always be
///         created with a constructor and read with <c>TryGetValue</c> or <see cref="Value" />. The case types should be distinct.
///     </para>
///     <para>
///         For a request that responds with a <c>Kesult</c>, <c>Send</c> returns the <typeparamref name="TResult" /> and throws for a
///         failure, and <c>SendFull</c> returns the <c>Kesult</c>. When <typeparamref name="TResult" /> is
///         <see cref="IAsyncEnumerable{T}" /> it is a stream request: <c>Stream</c> yields the items and throws for a failure.
///     </para>
/// </remarks>
/// <typeparam name="TResult">The type of a success.</typeparam>
/// <typeparam name="T1">The type of a failure.</typeparam>
/// <typeparam name="T2">The type of a failure.</typeparam>
/// <typeparam name="T3">The type of a failure.</typeparam>
[Union]
public readonly record struct Kesult<TResult, T1, T2, T3> : IUnion
{
    /// <summary>Creates a result that holds a success.</summary>
    /// <param name="value">The success.</param>
    public Kesult(TResult value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T1 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T2 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T3 value) => Value = value;

    /// <summary>What the result holds: one of its cases, or <see langword="null" /> for a default result.</summary>
    public object? Value { get; }

    /// <summary>Whether the result holds a value.</summary>
    public bool HasValue => Value is not null;

    /// <summary>Gets the value when the result holds a <c>TResult</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out TResult value)
    {
        if (Value is TResult held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T1</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T1 value)
    {
        if (Value is T1 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T2</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T2 value)
    {
        if (Value is T2 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T3</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T3 value)
    {
        if (Value is T3 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>A result that holds the success. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The success.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3>(TResult value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3>(T1 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3>(T2 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3>(T3 value) => new(value);
}

/// <summary>
///     The result of a request that can succeed with a <typeparamref name="TResult" /> or fail in 4 ways.
/// </summary>
/// <remarks>
///     <para>
///         A C# union, so it supports union conversions and exhaustive pattern matching where the compiler does. It can always be
///         created with a constructor and read with <c>TryGetValue</c> or <see cref="Value" />. The case types should be distinct.
///     </para>
///     <para>
///         For a request that responds with a <c>Kesult</c>, <c>Send</c> returns the <typeparamref name="TResult" /> and throws for a
///         failure, and <c>SendFull</c> returns the <c>Kesult</c>. When <typeparamref name="TResult" /> is
///         <see cref="IAsyncEnumerable{T}" /> it is a stream request: <c>Stream</c> yields the items and throws for a failure.
///     </para>
/// </remarks>
/// <typeparam name="TResult">The type of a success.</typeparam>
/// <typeparam name="T1">The type of a failure.</typeparam>
/// <typeparam name="T2">The type of a failure.</typeparam>
/// <typeparam name="T3">The type of a failure.</typeparam>
/// <typeparam name="T4">The type of a failure.</typeparam>
[Union]
public readonly record struct Kesult<TResult, T1, T2, T3, T4> : IUnion
{
    /// <summary>Creates a result that holds a success.</summary>
    /// <param name="value">The success.</param>
    public Kesult(TResult value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T1 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T2 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T3 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T4 value) => Value = value;

    /// <summary>What the result holds: one of its cases, or <see langword="null" /> for a default result.</summary>
    public object? Value { get; }

    /// <summary>Whether the result holds a value.</summary>
    public bool HasValue => Value is not null;

    /// <summary>Gets the value when the result holds a <c>TResult</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out TResult value)
    {
        if (Value is TResult held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T1</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T1 value)
    {
        if (Value is T1 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T2</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T2 value)
    {
        if (Value is T2 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T3</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T3 value)
    {
        if (Value is T3 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T4</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T4 value)
    {
        if (Value is T4 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>A result that holds the success. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The success.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4>(TResult value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4>(T1 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4>(T2 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4>(T3 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4>(T4 value) => new(value);
}

/// <summary>
///     The result of a request that can succeed with a <typeparamref name="TResult" /> or fail in 5 ways.
/// </summary>
/// <remarks>
///     <para>
///         A C# union, so it supports union conversions and exhaustive pattern matching where the compiler does. It can always be
///         created with a constructor and read with <c>TryGetValue</c> or <see cref="Value" />. The case types should be distinct.
///     </para>
///     <para>
///         For a request that responds with a <c>Kesult</c>, <c>Send</c> returns the <typeparamref name="TResult" /> and throws for a
///         failure, and <c>SendFull</c> returns the <c>Kesult</c>. When <typeparamref name="TResult" /> is
///         <see cref="IAsyncEnumerable{T}" /> it is a stream request: <c>Stream</c> yields the items and throws for a failure.
///     </para>
/// </remarks>
/// <typeparam name="TResult">The type of a success.</typeparam>
/// <typeparam name="T1">The type of a failure.</typeparam>
/// <typeparam name="T2">The type of a failure.</typeparam>
/// <typeparam name="T3">The type of a failure.</typeparam>
/// <typeparam name="T4">The type of a failure.</typeparam>
/// <typeparam name="T5">The type of a failure.</typeparam>
[Union]
public readonly record struct Kesult<TResult, T1, T2, T3, T4, T5> : IUnion
{
    /// <summary>Creates a result that holds a success.</summary>
    /// <param name="value">The success.</param>
    public Kesult(TResult value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T1 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T2 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T3 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T4 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T5 value) => Value = value;

    /// <summary>What the result holds: one of its cases, or <see langword="null" /> for a default result.</summary>
    public object? Value { get; }

    /// <summary>Whether the result holds a value.</summary>
    public bool HasValue => Value is not null;

    /// <summary>Gets the value when the result holds a <c>TResult</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out TResult value)
    {
        if (Value is TResult held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T1</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T1 value)
    {
        if (Value is T1 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T2</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T2 value)
    {
        if (Value is T2 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T3</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T3 value)
    {
        if (Value is T3 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T4</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T4 value)
    {
        if (Value is T4 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T5</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T5 value)
    {
        if (Value is T5 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>A result that holds the success. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The success.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5>(TResult value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5>(T1 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5>(T2 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5>(T3 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5>(T4 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5>(T5 value) => new(value);
}

/// <summary>
///     The result of a request that can succeed with a <typeparamref name="TResult" /> or fail in 6 ways.
/// </summary>
/// <remarks>
///     <para>
///         A C# union, so it supports union conversions and exhaustive pattern matching where the compiler does. It can always be
///         created with a constructor and read with <c>TryGetValue</c> or <see cref="Value" />. The case types should be distinct.
///     </para>
///     <para>
///         For a request that responds with a <c>Kesult</c>, <c>Send</c> returns the <typeparamref name="TResult" /> and throws for a
///         failure, and <c>SendFull</c> returns the <c>Kesult</c>. When <typeparamref name="TResult" /> is
///         <see cref="IAsyncEnumerable{T}" /> it is a stream request: <c>Stream</c> yields the items and throws for a failure.
///     </para>
/// </remarks>
/// <typeparam name="TResult">The type of a success.</typeparam>
/// <typeparam name="T1">The type of a failure.</typeparam>
/// <typeparam name="T2">The type of a failure.</typeparam>
/// <typeparam name="T3">The type of a failure.</typeparam>
/// <typeparam name="T4">The type of a failure.</typeparam>
/// <typeparam name="T5">The type of a failure.</typeparam>
/// <typeparam name="T6">The type of a failure.</typeparam>
[Union]
public readonly record struct Kesult<TResult, T1, T2, T3, T4, T5, T6> : IUnion
{
    /// <summary>Creates a result that holds a success.</summary>
    /// <param name="value">The success.</param>
    public Kesult(TResult value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T1 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T2 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T3 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T4 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T5 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T6 value) => Value = value;

    /// <summary>What the result holds: one of its cases, or <see langword="null" /> for a default result.</summary>
    public object? Value { get; }

    /// <summary>Whether the result holds a value.</summary>
    public bool HasValue => Value is not null;

    /// <summary>Gets the value when the result holds a <c>TResult</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out TResult value)
    {
        if (Value is TResult held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T1</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T1 value)
    {
        if (Value is T1 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T2</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T2 value)
    {
        if (Value is T2 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T3</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T3 value)
    {
        if (Value is T3 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T4</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T4 value)
    {
        if (Value is T4 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T5</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T5 value)
    {
        if (Value is T5 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T6</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T6 value)
    {
        if (Value is T6 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>A result that holds the success. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The success.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6>(TResult value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6>(T1 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6>(T2 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6>(T3 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6>(T4 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6>(T5 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6>(T6 value) => new(value);
}

/// <summary>
///     The result of a request that can succeed with a <typeparamref name="TResult" /> or fail in 7 ways.
/// </summary>
/// <remarks>
///     <para>
///         A C# union, so it supports union conversions and exhaustive pattern matching where the compiler does. It can always be
///         created with a constructor and read with <c>TryGetValue</c> or <see cref="Value" />. The case types should be distinct.
///     </para>
///     <para>
///         For a request that responds with a <c>Kesult</c>, <c>Send</c> returns the <typeparamref name="TResult" /> and throws for a
///         failure, and <c>SendFull</c> returns the <c>Kesult</c>. When <typeparamref name="TResult" /> is
///         <see cref="IAsyncEnumerable{T}" /> it is a stream request: <c>Stream</c> yields the items and throws for a failure.
///     </para>
/// </remarks>
/// <typeparam name="TResult">The type of a success.</typeparam>
/// <typeparam name="T1">The type of a failure.</typeparam>
/// <typeparam name="T2">The type of a failure.</typeparam>
/// <typeparam name="T3">The type of a failure.</typeparam>
/// <typeparam name="T4">The type of a failure.</typeparam>
/// <typeparam name="T5">The type of a failure.</typeparam>
/// <typeparam name="T6">The type of a failure.</typeparam>
/// <typeparam name="T7">The type of a failure.</typeparam>
[Union]
public readonly record struct Kesult<TResult, T1, T2, T3, T4, T5, T6, T7> : IUnion
{
    /// <summary>Creates a result that holds a success.</summary>
    /// <param name="value">The success.</param>
    public Kesult(TResult value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T1 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T2 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T3 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T4 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T5 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T6 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T7 value) => Value = value;

    /// <summary>What the result holds: one of its cases, or <see langword="null" /> for a default result.</summary>
    public object? Value { get; }

    /// <summary>Whether the result holds a value.</summary>
    public bool HasValue => Value is not null;

    /// <summary>Gets the value when the result holds a <c>TResult</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out TResult value)
    {
        if (Value is TResult held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T1</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T1 value)
    {
        if (Value is T1 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T2</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T2 value)
    {
        if (Value is T2 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T3</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T3 value)
    {
        if (Value is T3 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T4</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T4 value)
    {
        if (Value is T4 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T5</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T5 value)
    {
        if (Value is T5 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T6</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T6 value)
    {
        if (Value is T6 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T7</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T7 value)
    {
        if (Value is T7 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>A result that holds the success. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The success.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>(TResult value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>(T1 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>(T2 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>(T3 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>(T4 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>(T5 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>(T6 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7>(T7 value) => new(value);
}

/// <summary>
///     The result of a request that can succeed with a <typeparamref name="TResult" /> or fail in 8 ways.
/// </summary>
/// <remarks>
///     <para>
///         A C# union, so it supports union conversions and exhaustive pattern matching where the compiler does. It can always be
///         created with a constructor and read with <c>TryGetValue</c> or <see cref="Value" />. The case types should be distinct.
///     </para>
///     <para>
///         For a request that responds with a <c>Kesult</c>, <c>Send</c> returns the <typeparamref name="TResult" /> and throws for a
///         failure, and <c>SendFull</c> returns the <c>Kesult</c>. When <typeparamref name="TResult" /> is
///         <see cref="IAsyncEnumerable{T}" /> it is a stream request: <c>Stream</c> yields the items and throws for a failure.
///     </para>
/// </remarks>
/// <typeparam name="TResult">The type of a success.</typeparam>
/// <typeparam name="T1">The type of a failure.</typeparam>
/// <typeparam name="T2">The type of a failure.</typeparam>
/// <typeparam name="T3">The type of a failure.</typeparam>
/// <typeparam name="T4">The type of a failure.</typeparam>
/// <typeparam name="T5">The type of a failure.</typeparam>
/// <typeparam name="T6">The type of a failure.</typeparam>
/// <typeparam name="T7">The type of a failure.</typeparam>
/// <typeparam name="T8">The type of a failure.</typeparam>
[Union]
public readonly record struct Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8> : IUnion
{
    /// <summary>Creates a result that holds a success.</summary>
    /// <param name="value">The success.</param>
    public Kesult(TResult value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T1 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T2 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T3 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T4 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T5 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T6 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T7 value) => Value = value;

    /// <summary>Creates a result that holds a failure.</summary>
    /// <param name="value">The failure.</param>
    public Kesult(T8 value) => Value = value;

    /// <summary>What the result holds: one of its cases, or <see langword="null" /> for a default result.</summary>
    public object? Value { get; }

    /// <summary>Whether the result holds a value.</summary>
    public bool HasValue => Value is not null;

    /// <summary>Gets the value when the result holds a <c>TResult</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out TResult value)
    {
        if (Value is TResult held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T1</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T1 value)
    {
        if (Value is T1 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T2</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T2 value)
    {
        if (Value is T2 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T3</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T3 value)
    {
        if (Value is T3 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T4</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T4 value)
    {
        if (Value is T4 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T5</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T5 value)
    {
        if (Value is T5 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T6</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T6 value)
    {
        if (Value is T6 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T7</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T7 value)
    {
        if (Value is T7 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Gets the value when the result holds a <c>T8</c>.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Whether the result holds one.</returns>
    public bool TryGetValue([MaybeNullWhen(false)] out T8 value)
    {
        if (Value is T8 held)
        {
            value = held;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>A result that holds the success. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The success.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(TResult value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(T1 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(T2 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(T3 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(T4 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(T5 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(T6 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(T7 value) => new(value);

    /// <summary>A result that holds the failure. C# does not apply it to an interface type: use the constructor there.</summary>
    /// <param name="value">The failure.</param>
    public static implicit operator Kesult<TResult, T1, T2, T3, T4, T5, T6, T7, T8>(T8 value) => new(value);
}
