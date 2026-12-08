using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace ZUGFeRD.PDF
{
    /// <summary>Independently validates all PDF/A-3b requirements, not only the XMP identification.</summary>
    public interface IPdfA3Verifier
    {
        /// <summary>Validates the supplied read-only PDF from position zero. Returns true only for a complete conforming document.</summary>
        Task<bool> IsPdfA3BAsync(Stream pdf, CancellationToken cancellationToken);
    }
}
