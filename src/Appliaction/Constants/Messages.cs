namespace Application.Constants;

public static class Messages
{
    public static class Users
    {
        public const string Created = "User created successfully.";
        public const string Updated = "User updated sccessfully.";
        public const string Deleted = "User deleted successfully.";
        public const string Fetched = "User fetched successfully.";
        public const string FetchedAll = "All users fetched successfully.";
        public const string EmailAlreadyExists =
            "User Email address already exists is the database .";
        public const string NotFound = "User was not found.";
        public const string ListEmpty =
            "Users list is empty as no users are available for this category/ role yet.";
    }

    public static class Validation
    {
        public const string Required = " field is required.";
        public const string InvalidEmail = "A valid email address is required.";
        public const string PasswordsDoNotMatch = "Passwords do not match.";
    }
}
