namespace CleanArchitectureIdentityTemplate.Application.ResultModels
{
    public class Result<T> where T : class
    {
        public bool Succeeded { get; set; }
        public int? StatusCode { get; set; }
        public string? Message { get; set; }
        public IEnumerable<string>? Errors { get; set; }
        public T? Data { get; set; }
    }
}
