/* Jeff O'Hara
 * 6/23/2026
 * 
 * HomeMaintenanceTracker app built "professionally" instead of the old version for "learning".
 */

// Allows homeowners to create, manage, and track maintenance tasks by priority, due date, and completion status.
// The application features a professional multi-class architecture with JSON data persistence, ensuring tasks
// are automatically saved between sessions while providing dashboard reporting and overdue task tracking.

using HomeMaintenanceTracker;

AppManager app = new AppManager();
app.Run();