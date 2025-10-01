using Microsoft.AspNetCore.Identity;

namespace SharedClassLibrary.Ext
{
    public static class ExtApp
    {
        public static string GetErrors(IEnumerable<IdentityError> identityErrors){
            var errors = "";
            foreach(var error in identityErrors)
                switch(error.Code){
                    case nameof(IdentityErrorDescriber.DuplicateUserName):
                        errors += $"- [Такое имя пользователя уже существует]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.DuplicateEmail):
                        errors += $"- [Такой email уже указан]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.InvalidUserName):
                        errors += $"- [Некорректное имя пользователя]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.PasswordTooShort):
                        errors += $"- [Пароль слишком короткий]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.PasswordRequiresDigit):
                        errors += $"- [Некорректный пароль]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.PasswordRequiresLower):
                        errors += $"- [Некорректный пароль]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.PasswordMismatch):
                        errors += $"- [Некорректный пароль]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.PasswordRequiresNonAlphanumeric):
                        errors += $"- [Некорректный пароль]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.PasswordRequiresUniqueChars):
                        errors += $"- [Некорректный пароль]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.PasswordRequiresUpper):
                        errors += $"- [Некорректный пароль]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.InvalidRoleName):
                        errors += $"- [Некорректное название роли]: {error.Description} \n\n";
                        break;
                    case nameof(IdentityErrorDescriber.DuplicateRoleName):
                        errors += $"- [Такое название роли уже существует]: {error.Description} \n\n";
                        break;

                    default: 
                        errors += "Неизвестная ошибка";
                        break;
                };
            return errors;
        }
    }
}