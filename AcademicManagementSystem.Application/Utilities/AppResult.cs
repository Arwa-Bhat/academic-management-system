namespace AcademicManagementSystem.Application.Utilities
{
    public class AppResult<T>
    {
        public string Message { get; set; } = string.Empty;
        public bool isSuccess { get; set; }
        public T? Data {  get; set; }

        public static AppResult<T> Success(T Data,string message="" ) =>
        new (){ Data = Data, isSuccess = true, Message = message };
        public static AppResult<T> Failure(string message) =>
            new () { Message = message,isSuccess=false };

       
    }
}
