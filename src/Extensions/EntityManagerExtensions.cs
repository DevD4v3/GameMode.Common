namespace GameMode.Common;

/// <summary>
/// Provides extension methods for entity managers.
/// </summary>
public static class EntityManagerExtensions
{
    /// <summary>
    /// Gets the component of the specified type attached to the entity.
    /// </summary>
    /// <typeparam name="T">The type of component to retrieve.</typeparam>
    /// <param name="entityManager">The entity manager.</param>
    /// <param name="entityId">The identifier of the entity.</param>
    /// <returns>The component attached to the entity.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the entity does not have a component of the specified type.
    /// </exception>
    public static T GetRequiredComponent<T>(this IEntityManager entityManager, EntityId entityId) 
        where T : Component
    {
        return entityManager.GetComponent<T>(entityId)
            ?? throw new InvalidOperationException(
                $"Entity '{entityId}' does not have the required component '{typeof(T).Name}'.");
    }
}
