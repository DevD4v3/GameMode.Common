namespace GameMode.Common;

/// <summary>
/// Provides extension methods for components.
/// </summary>
public static class ComponentExtensions
{
    /// <summary>
    /// Gets the component of the specified type attached to the component.
    /// </summary>
    /// <typeparam name="T">The type of component to retrieve.</typeparam>
    /// <param name="component">The component to search from.</param>
    /// <returns>The attached component.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the component does not have an attached component of the specified type.
    /// </exception>
    public static T GetRequiredComponent<T>(this Component component) 
        where T : Component
    {
        return component.GetComponent<T>()
            ?? throw new InvalidOperationException(
                $"Component '{component.GetType().Name}' does not have the required component '{typeof(T).Name}'.");
    }
}
