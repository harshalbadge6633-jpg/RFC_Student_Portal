namespace RFC_Student_Portal.Services.Interface
{
    public interface IUserContextService
    {
        int GetStudentId();
        int GetAcademicSessionId();
        string GetBearerToken();
    }
}
