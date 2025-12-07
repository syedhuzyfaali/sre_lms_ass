// =====================================================
// COURSE OFFERING ASSIGNMENT SERVICE
// =====================================================

using sre_lms_ass.dataaccess;
using sre_lms_ass.models;
using System;

/// <summary>
/// Service for assigning teachers to course offerings.
/// Handles:
/// - Validating assignment requests
/// - Checking for conflicts
/// - Performing assignment
/// - Unassigning teachers
/// 
/// Called by: AddCourseOfferingForm
/// Calls: CourseOfferingDataAccessLayer, TeacherDataAccessLayer
/// 
/// Implements sequence diagram messages 11-14:
/// "select offering" → "set offering" → "add professor" → database update
/// </summary>
/// 

namespace sre_lms_ass.businesslogic.Services
{
    public class CourseOfferingAssignmentService
    {
        private readonly CourseOfferingDataAccessLayer _offeringDal;
        private readonly TeacherDataAccessLayer _teacherDal;

        public CourseOfferingAssignmentService(
            CourseOfferingDataAccessLayer offeringDal,
            TeacherDataAccessLayer teacherDal)
        {
            _offeringDal = offeringDal ?? throw new ArgumentNullException(nameof(offeringDal));
            _teacherDal = teacherDal ?? throw new ArgumentNullException(nameof(teacherDal));
        }

        /// <summary>
        /// Assign a teacher to a course offering.
        /// 
        /// Implements messages 11-14 of sequence diagram:
        /// message 11: "select offering"
        /// message 12: "set offering" 
        /// message 13: "add professor"
        /// message 14: database update
        /// 
        /// BUSINESS LOGIC (VALIDATION):
        /// 1. Validate inputs: offeringId > 0, teacherId > 0
        /// 2. Get offering from database
        /// 3. Check if offering exists
        /// 4. Check if offering is cancelled (if yes, reject)
        /// 5. Check if already assigned (if yes and no overwrite flag, ask user)
        /// 6. Get teacher from database
        /// 7. Check if teacher exists and is active
        /// 8. If all validations pass: update offering in database
        /// 9. Set TeacherId, Status = "Assigned", AssignedOn timestamp
        /// 10. Return success message
        /// 
        /// RETURNS: (success: bool, message: string)
        /// Example: (true, "Successfully assigned Dr. Alice to MATH101 Section A")
        ///          (false, "This offering is already assigned to Dr. Bob")
        /// </summary>
        public (bool Success, string Message) AssignTeacherToOffering(
            int offeringId,
            int teacherId,
            bool overwriteExisting = false)
        {
            // Input validation
            if (offeringId <= 0)
                return (false, "Invalid offering ID.");

            if (teacherId <= 0)
                return (false, "Invalid teacher ID.");

            try
            {
                // Get offering with all related info
                CourseOffering offering = _offeringDal.GetOfferingById(offeringId);

                if (offering == null)
                    return (false, "Offering not found.");

                // Check if offering is cancelled
                if (offering.Status == "Cancelled")
                    return (false, "Cannot assign a cancelled offering.");

                // Check if already assigned
                if (offering.TeacherId.HasValue && !overwriteExisting)
                {
                    string currentTeacher = string.IsNullOrEmpty(offering.TeacherName)
                        ? "another teacher"
                        : offering.TeacherName;

                    return (false,
                        $"This offering is already assigned to {currentTeacher}. Overwrite?");
                }

                // Verify teacher exists and is active
                Teacher teacher = _teacherDal.GetTeacherById(teacherId);

                if (teacher == null)
                    return (false, "Teacher not found or is inactive.");

                if (!teacher.IsActive)
                    return (false, "Cannot assign inactive teacher to offering.");

                // Perform assignment
                bool assignmentSuccess = _offeringDal.AssignTeacherToOffering(offeringId, teacherId);

                if (!assignmentSuccess)
                    return (false, "Failed to save assignment to database.");

                // Success
                return (true,
                    $"Successfully assigned {teacher.FullName} to {offering.CourseCode} " +
                    $"(Section {offering.Section}) for {offering.Semester}.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Assignment error: {ex.Message}");
                return (false, "Failed to save assignment. Please try again.");
            }
        }

        /// <summary>
        /// Unassign a teacher from a course offering.
        /// Sets offering back to "Unassigned" status.
        /// 
        /// BUSINESS LOGIC:
        /// 1. Validate offering ID
        /// 2. Get offering
        /// 3. Check if offering exists
        /// 4. Check if offering has a teacher assigned
        /// 5. Remove assignment (set TeacherId = NULL, Status = "Unassigned")
        /// 6. Return success message
        /// </summary>
        public (bool Success, string Message) UnassignTeacherFromOffering(int offeringId)
        {
            if (offeringId <= 0)
                return (false, "Invalid offering ID.");

            try
            {
                CourseOffering offering = _offeringDal.GetOfferingById(offeringId);

                if (offering == null)
                    return (false, "Offering not found.");

                if (!offering.TeacherId.HasValue)
                    return (false, "This offering is not assigned to any teacher.");

                string teacherName = offering.TeacherName ?? "Unknown";

                bool unassignSuccess = _offeringDal.UnassignTeacherFromOffering(offeringId);

                if (!unassignSuccess)
                    return (false, "Failed to remove assignment from database.");

                return (true,
                    $"Successfully unassigned {teacherName} from " +
                    $"{offering.CourseCode} (Section {offering.Section}).");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Unassignment error: {ex.Message}");
                return (false, "Failed to remove assignment. Please try again.");
            }
        }

        /// <summary>
        /// Check if an offering is available for assignment.
        /// An offering is available if:
        /// - It exists
        /// - It's not cancelled
        /// </summary>
        public bool IsOfferingAvailable(int offeringId)
        {
            try
            {
                CourseOffering offering = _offeringDal.GetOfferingById(offeringId);

                if (offering == null)
                    return false;

                return offering.Status != "Cancelled";
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Get full details of an offering.
        /// Used for display in forms.
        /// </summary>
        public CourseOffering GetOfferingDetails(int offeringId)
        {
            try
            {
                return _offeringDal.GetOfferingById(offeringId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching offering details: {ex.Message}");
                return null;
            }
        }
    }
}