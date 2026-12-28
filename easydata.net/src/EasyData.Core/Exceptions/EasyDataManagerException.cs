using System;

namespace EasyData
{
    /// <summary>The base class for the exceptions thrown by an <see cref="EasyData.Services.EasyDataManager"/>.</summary>
    public class EasyDataManagerException : Exception
    {
        /// <summary>Initializes a new instance of the <see cref="EasyDataManagerException"/> class.</summary>
        /// <param name="message">The error message.</param>
        public EasyDataManagerException(string message) : base(message)
        { }
    }

    /// <summary>The exception thrown when a record with the requested key is not found.</summary>
    public class RecordNotFoundException : EasyDataManagerException
    {
        /// <summary>Initializes a new instance of the <see cref="RecordNotFoundException"/> class.</summary>
        /// <param name="sourceId">The ID of the source (entity) searched.</param>
        /// <param name="recordKey">The key of the record.</param>
        public RecordNotFoundException(string sourceId, string recordKey)
            : base($"Can't found the record with ID {recordKey} in {sourceId}")
        { }
    }

    /// <summary>The exception thrown when the requested source (entity) is not found.</summary>
    public class ContainerNotFoundException : EasyDataManagerException
    {
        /// <summary>Initializes a new instance of the <see cref="ContainerNotFoundException"/> class.</summary>
        /// <param name="sourceId">The ID of the source.</param>
        public ContainerNotFoundException(string sourceId) : base($"Container is not found: {sourceId}")
        { }
    }
}
