// =====================================================
// TEACHER COURSE SERVICE
// =====================================================

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using sre_lms_ass.dataaccess;
using sre_lms_ass.models;

/// <summary>
/// Service for course-related operations.
/// Handles:
/// - Getting available semesters
/// - Getting all courses
/// - Getting offerings for a course
/// - Getting teacher's current assignments
/// 
/// Called by: TeacherCourseOptionsForm, AddCourseOfferingForm
/// Calls: CourseDataAccessLayer, CourseOfferingDataAccessLayer
/// 
/// Implements sequence diagram messages 3-6:
/// "enter semester" → "display courses" → "select course" → "display offerings"
/// </summary>
/// 

namespace sre_lms_ass.businesslogic.Services { 
public class TeacherCourseService
{
    private readonly CourseDataAccessLayer _courseDal;
    private readonly CourseOfferingDataAccessLayer _offeringDal;

    public TeacherCourseService(
        CourseDataAccessLayer courseDal,
        CourseOfferingDataAccessLayer offeringDal)
    {
        _courseDal = courseDal ?? throw new ArgumentNullException(nameof(courseDal));
        _offeringDal = offeringDal ?? throw new ArgumentNullException(nameof(offeringDal));
    }

    /// <summary>
    /// Get all available semesters.
    /// Used to populate semester ComboBox in TeacherCourseOptionsForm.
    /// 
    /// Implements message 3: "enter semester"
    /// 
    /// BUSINESS LOGIC:
    /// 1. Call DAL to get list of distinct semesters
    /// 2. Sort newest first
    /// 3. Return to form
    /// </summary>
    public List<string> GetAvailableSemesters()
    {
        try
        {
            List<string> semesters = _offeringDal.GetAvailableSemesters();
            return semesters ?? new List<string>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error fetching semesters: {ex.Message}");
            return new List<string>();
        }
    }

    /// <summary>
    /// Get all active courses.
    /// Used to populate course ComboBox in AddCourseOfferingForm.
    /// 
    /// Implements message 5: "display [available courses]"
    /// 
    /// BUSINESS LOGIC:
    /// 1. Call DAL to get all active courses
    /// 2. Sort by course code
    /// 3. Return list of courses
    /// </summary>
    public List<Course> GetAllCourses()
    {
        try
        {
            List<Course> courses = _courseDal.GetAllActiveCourses();
            return courses?.OrderBy(c => c.CourseCode).ToList() ?? new List<Course>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error fetching courses: {ex.Message}");
            return new List<Course>();
        }
    }

    /// <summary>
    /// Get offerings for a specific course and semester.
    /// Used to populate offerings DataGridView.
    /// 
    /// Implements messages 6 ("select Math 101") and 7 ("display offerings"):
    /// 
    /// BUSINESS LOGIC:
    /// 1. Validate inputs (courseId > 0, semester not empty)
    /// 2. Call DAL to get offerings
    /// 3. Return filtered list
    /// 
    /// DISPLAY INFO:
    /// - Each offering shows: Section, Schedule, Capacity, Status
    /// - If already assigned, shows teacher name
    /// </summary>
    public List<CourseOffering> GetOfferingsByCourseAndSemester(int courseId, string semester)
    {
        if (courseId <= 0)
        {
            System.Diagnostics.Debug.WriteLine("Invalid course ID");
            return new List<CourseOffering>();
        }

        if (string.IsNullOrWhiteSpace(semester))
        {
            System.Diagnostics.Debug.WriteLine("Semester cannot be empty");
            return new List<CourseOffering>();
        }

        try
        {
            List<CourseOffering> offerings = _offeringDal.GetOfferingsByCourseAndSemester(courseId, semester);
            return offerings ?? new List<CourseOffering>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error fetching offerings: {ex.Message}");
            return new List<CourseOffering>();
        }
    }

    /// <summary>
    /// Get all offerings assigned to a teacher in a semester.
    /// Shows teacher's current schedule/assignments.
    /// 
    /// BUSINESS LOGIC:
    /// 1. Validate inputs
    /// 2. Call DAL to get teacher's offerings
    /// 3. Return list sorted by course code and section
    /// 
    /// Used by: TeacherCourseOptionsForm to display summary of assignments
    /// </summary>
    public List<CourseOffering> GetTeacherAssignments(int teacherId, string semester)
    {
        if (teacherId <= 0)
        {
            System.Diagnostics.Debug.WriteLine("Invalid teacher ID");
            return new List<CourseOffering>();
        }

        if (string.IsNullOrWhiteSpace(semester))
        {
            System.Diagnostics.Debug.WriteLine("Semester cannot be empty");
            return new List<CourseOffering>();
        }

        try
        {
            List<CourseOffering> assignments = _offeringDal.GetOfferingsByTeacherAndSemester(teacherId, semester);
            return assignments ?? new List<CourseOffering>();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error fetching teacher assignments: {ex.Message}");
            return new List<CourseOffering>();
        }
    }

    /// <summary>
    /// Validate that a semester exists.
    /// Used for input validation.
    /// </summary>
    public bool ValidateSemester(string semester)
    {
        if (string.IsNullOrWhiteSpace(semester))
            return false;

        try
        {
            List<string> semesters = GetAvailableSemesters();
            return semesters.Contains(semester);
        }
        catch
        {
            return false;
        }
    }
}
}