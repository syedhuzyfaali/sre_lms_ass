// =====================================================
// KEY POINTS ABOUT THIS SERVICE LAYER
// =====================================================

/*
RESPONSIBILITIES OF EACH SERVICE:

1. TeacherAuthenticationService
   - Password hashing and verification
   - Teacher validation
   - Login logic
   - Does NOT directly access database (uses DAL)
   - Does NOT make business decisions about courses

2. TeacherCourseService
   - Gets data from DAL
   - Applies sorting/filtering logic
   - Validates semesters and courses
   - Does NOT modify database
   - Read-only operations

3. CourseOfferingAssignmentService
   - Validates assignment request
   - Checks business rules (not cancelled, teacher active)
   - Calls DAL to modify database
   - Returns success/failure with messages
   - Handles overwrite logic

4. ValidationService
   - Pure validation logic
   - No database access
   - Used by multiple services
   - Consistent validation rules

WHY SEPARATE FROM DAL?
- DAL handles "how to get data from database"
- Service handles "what to do with data"
- Service can validate before database operations
- Service can combine multiple DAL calls
- Easy to test (mock DAL, test service logic)
- Easy to change business rules without touching DAL

EXAMPLE:
Login flow:
1. Form gets username/password from user
2. Form calls TeacherAuthenticationService.Authenticate()
3. Service calls TeacherDataAccessLayer.GetTeacherByUsername()
4. DAL executes SQL query, returns Teacher object
5. Service verifies password hash
6. Service returns (success, teacher, error)
7. Form handles result (show error or open next form)

Each layer only knows about the layer below it.
*/