namespace TestForge.Reqnroll.TableAssist
{
    /// <summary>
    /// Controls validation behavior during table-to-object mapping.
    /// </summary>
    public sealed class TableMappingOptions
    {
        /// <summary>
        /// Gets or sets whether table columns that do not match a property or field should throw.
        /// </summary>
        public bool ThrowOnUnknownMembers { get; set; } = true;

        /// <summary>
        /// Gets or sets whether a property or field that cannot be assigned should throw.
        /// </summary>
        public bool ThrowOnUnreadableMembers { get; set; } = true;
    }
}
