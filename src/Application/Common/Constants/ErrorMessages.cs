namespace Application.Common.Constants;

public static class ErrorMessages
{
    public const string NotFound = "Not Found";
    public const string EntityNotFound = "Entity Not Found";

    #region Auth & Admin

    public const string WRONG_USERNAME_PASSWORD = "Username or password wrong.";
    public const string USER_NOT_FOUND = "User not found";
    public const string UNABLE_DELETE_USER = "Unable to delete the user";
    public const string UNABLE_CREATE_USER = "Unable to create the user";
    public const string UNABLE_UPDATE_USER = "Unable to update the user";
    public const string ROLE_NOT_FOUND = "Role not found";
    public const string UNABLE_DELETE_ROLE = "Unable to delete the role";
    public const string UNABLE_CREATE_ROLE = "Unable to create the role";
    public const string UNABLE_UPDATE_ROLE = "Unable to update the role";
    public const string UNABLE_UPDATE_PERMISSION = "Unable to update the permission";
    public const string USER_INACTIVE = "User is inactive";
    public const string PHONE_ALREADY_EXISTS = "This phone number is already registered";

    public const string TOKEN_DID_NOT_MATCH = "Token did not match any users.";
    public const string TOKEN_NOT_ACTIVE = "Token Not Active.";
    public const string INVALID_TOKEN = "Invalid Token";
    public const string INVALID_OTP = "The code is invalid or has expired.";

    #endregion

    #region Sales
    public const string AtleastOneSaleItemRequired = "At least one sale item is required.";
    public const string InvalidSaleItem = "Invalid sale item information.";
    public const string InvalidDiscountAmount = "Invalid discount amount.";
    public const string CustomerNotFound = "Customer not found.";
    public const string PaymentNotFound = "Payment not found.";
    public const string CustomerWithThisPhoneNumberExist = "Customer with this phone number already exist.";
    public const string PaymentMustBeGreaterThanZero = "Payment amount must be greater than zero.";
    #endregion
}