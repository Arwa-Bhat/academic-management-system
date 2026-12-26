namespace AcademicManagementSystem.Application.IContextAccessor
{
    public interface IContext
    {
        public Guid UserId();
        public string UserName();
        public string UserRole();

    }
}
