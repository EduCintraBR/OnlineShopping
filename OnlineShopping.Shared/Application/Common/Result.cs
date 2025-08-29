using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShopping.Shared.Application.Common
{
    /// <summary>
    /// Uma classe base para resultados de operações que não retornam um valor.
    /// </summary>
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string Error { get; }

        protected Result(bool isSuccess, string error)
        {
            if (isSuccess && !string.IsNullOrEmpty(error))
                throw new InvalidOperationException("Não pode haver erro em um resultado de sucesso.");
            if (!isSuccess && string.IsNullOrEmpty(error))
                throw new InvalidOperationException("Um resultado de falha precisa de uma mensagem de erro.");

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, string.Empty);
        public static Result Failure(string error) => new(false, error);

        // Métodos utilitários para facilitar o encadeamento de resultados.
        public static Result<T> Success<T>(T value) => Result<T>.Success(value);
        public static Result<T> Failure<T>(string error) => Result<T>.Failure(error);
    }


    /// <summary>
    /// Representa o resultado de uma operação que pode ter sucesso (com um valor) ou falhar (com um erro).
    /// </summary>
    /// <typeparam name="T">O tipo do valor em caso de sucesso.</typeparam>
    public class Result<T> : Result
    {
        private readonly T _value;

        public T Value => IsSuccess
            ? _value
            : throw new InvalidOperationException("Não se pode acessar o valor de um resultado com falha.");

        protected Result(T value, bool isSuccess, string error)
            : base(isSuccess, error)
        {
            _value = value;
        }

        public static Result<T> Success(T value) => new(value, true, string.Empty);

        public new static Result<T> Failure(string error) => new(default!, false, error);
    }
}
