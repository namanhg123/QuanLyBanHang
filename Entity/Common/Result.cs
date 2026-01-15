namespace Entity.Common
{
    public class Result
    {
        public bool IsSuccess { get; private set; }
        public string ErrorMessage { get; private set; }

        public static Result Ok()
        {
            return new Result { IsSuccess = true };
        }

        public static Result Fail(string errorMessage)
        {
            return new Result { IsSuccess = false, ErrorMessage = errorMessage };
        }
    }

    public class Result<T>
    {
        public bool IsSuccess { get; private set; }
        public string ErrorMessage { get; private set; }
        public T Data { get; private set; }

        public static Result<T> Ok(T data)
        {
            return new Result<T> { IsSuccess = true, Data = data };
        }

        public static Result<T> Fail(string errorMessage)
        {
            return new Result<T> { IsSuccess = false, ErrorMessage = errorMessage };
        }
    }
}
