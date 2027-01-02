namespace IcyCups.Core
{
    /// <summary>Which cells a fall step looks at. All three give the same grid; only the cost differs.</summary>
    public enum FallMode
    {
        /// <summary>A: every cell. Kept as the reference for tests and the benchmark.</summary>
        FullScan,

        /// <summary>B: every row of the columns where something moved, and their neighbours.</summary>
        AwakeColumns,

        /// <summary>C: as B, but each column starts from the lowest row that can move. Looks at every cell while most grains fall.</summary>
        AwakeRows
    }
}
