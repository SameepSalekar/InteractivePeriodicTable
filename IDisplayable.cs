// IDisplayable is used to make sure that classes can display their information.
// This interface provides a standard way for the classes to display their information.
// Any class that implements this interface must provide basic and detailed display methods.

public interface IDisplayable
{
    // Displays a short and basic information
    void DisplayBasicInfo();

    // Displays the complete information
    void DisplayDetailedInfo();
}