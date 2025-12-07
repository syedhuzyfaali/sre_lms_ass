// =====================================================
// TEACHER AUTHENTICATION SERVICE
// =====================================================

using sre_lms_ass.dataaccess;
using sre_lms_ass.models;
using System;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// Service for teacher authentication.
/// Handles:
/// - Username/password validation
/// - Password hashing and verification
/// - Login logic
/// 
/// Called by: LoginForm
/// Calls: TeacherDataAccessLayer
/// 
/// Implements sequence diagram message 1-2:
/// "enter password" → "verify password"
/// </summary>
/// 

namespace sre_lms_ass.businesslogic.Services {
public class TeacherAuthenticationService
{
    private readonly TeacherDataAccessLayer _teacherDal;

    public TeacherAuthenticationService(TeacherDataAccessLayer teacherDal)
    {
        _teacherDal = teacherDal ?? throw new ArgumentNullException(nameof(teacherDal));
    }

    /// <summary>
    /// Authenticate teacher with username and password.
    /// 
    /// BUSINESS LOGIC:
    /// 1. Validate inputs: username and password not empty
    /// 2. Query database for teacher by username (via DAL)
    /// 3. If teacher not found: return error "Invalid username or password"
    /// 4. If teacher found: verify password hash
    /// 5. If password incorrect: return error
    /// 6. If password correct AND teacher.IsActive == true: return success
    /// 
    /// WHY THIS LOGIC:
    /// - Don't reveal if username exists (security)
    /// - Check IsActive to prevent deactivated teachers from logging in
    /// - Constant-time password comparison prevents timing attacks
    /// 
    /// Returns: (success: bool, teacher: Teacher, errorMessage: string)
    /// Example: (true, teacherObject, null) on success
    ///          (false, null, "Invalid username or password") on failure
    /// </summary>
    public (bool Success, Teacher Teacher, string ErrorMessage) Authenticate(string username, string password)
    {
        // Input validation
        if (string.IsNullOrWhiteSpace(username))
            return (false, null, "Username is required.");

        if (string.IsNullOrWhiteSpace(password))
            return (false, null, "Password is required.");

        try
        {
            // Get teacher from database
            Teacher teacher = _teacherDal.GetTeacherByUsername(username);

            if (teacher == null)
            {
                // Username not found - deliberately vague for security
                return (false, null, "Invalid username or password.");
            }

            // Verify password
            bool passwordValid = VerifyPassword(password, teacher.PasswordHash);

            if (!passwordValid)
            {
                return (false, null, "Invalid username or password.");
            }

            // Check if teacher is active
            if (!teacher.IsActive)
            {
                return (false, null, "Your account has been deactivated. Please contact administrator.");
            }

            // Success
            return (true, teacher, null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Authentication error: {ex.Message}");
            return (false, null, "An error occurred during login. Please try again.");
        }
    }

    /// <summary>
    /// Hash a password using SHA256.
    /// 
    /// WHY SHA256?
    /// - Simple and suitable for student project
    /// - Irreversible (you can't unhash)
    /// - Deterministic (same password = same hash)
    /// 
    /// SECURITY NOTE:
    /// In production, use bcrypt, scrypt, or PBKDF2 with salt.
    /// This would be too slow to brute-force attack.
    /// 
    /// This implementation is for learning purposes.
    /// </summary>
    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Password cannot be empty", nameof(password));

        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                // Convert byte array to hex string
                return Convert.ToHexString(hashedBytes);
                //return hashedBytes.ToString();
            }
    }

    /// <summary>
    /// Verify password against stored hash.
    /// 
    /// PROCESS:
    /// 1. Hash the input password
    /// 2. Compare with stored hash using constant-time comparison
    /// 3. Return true if they match
    /// 
    /// Constant-time comparison:
    /// - Compares ALL bytes, not stopping at first difference
    /// - Prevents timing attacks where attacker can infer password length
    /// </summary>
    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(password))
            return false;

        if (string.IsNullOrWhiteSpace(passwordHash))
            return false;

        try
        {
            string hashOfInput = HashPassword(password);

                // Constant-time comparison
                // Don't use hashOfInput == passwordHash (not constant-time)
                return CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(hashOfInput),
                    Encoding.UTF8.GetBytes(passwordHash)
                );


        }
        catch
        {
            return false;
        }
    }
}
    }