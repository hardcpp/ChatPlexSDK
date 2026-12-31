using System.IO;

namespace CP_SDK.Animation.APNG.Chunks
{
    /// <summary>
    /// Enumeration of blend operations.
    /// </summary>
    internal enum EBlendOps
    {
        /// <summary>
        /// Do not blend use the source data.
        /// </summary>
        APNGBlendOpSource = 0,

        /// <summary>
        /// Perform composite blending.
        /// </summary>
        APNGBlendOpOver = 1
    }

    /// <summary>
    /// Enumeration of dispose operations.
    /// </summary>
    internal enum EDisposeOps
    {
        /// <summary>
        /// Does not clear any of the previous drawing.
        /// </summary>
        APNGDisposeOpNone = 0,

        /// <summary>
        /// Clears the background to transparent black before rendering.
        /// </summary>
        APNGDisposeOpBackground = 1,

        /// <summary>
        /// Draws using the previous frame as the base.
        /// </summary>
        APNGDisposeOpPrevious = 2
    }

    ////////////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////////////

    /// <summary>
    /// Animated PNG Frame Control chunk.
    /// </summary>
    internal class fcTLChunk : Chunk
    {
        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Sequence number of the animation chunk, starting from 0
        /// </summary>
        internal uint SequenceNumber { get; private set; }

        /// <summary>
        /// Width of the following frame
        /// </summary>
        internal uint Width { get; private set; }

        /// <summary>
        /// Height of the following frame
        /// </summary>
        internal uint Height { get; private set; }

        /// <summary>
        /// X position at which to render the following frame
        /// </summary>
        internal uint XOffset { get; private set; }

        /// <summary>
        /// Y position at which to render the following frame
        /// </summary>
        internal uint YOffset { get; private set; }

        /// <summary>
        /// Frame delay fraction numerator
        /// </summary>
        internal ushort DelayNumerator { get; private set; }

        /// <summary>
        /// Frame delay fraction denominator
        /// </summary>
        internal ushort DelayDenominator { get; private set; }

        /// <summary>
        /// Type of frame area disposal to be done after rendering this frame
        /// </summary>
        internal EDisposeOps DisposeOp { get; private set; }

        /// <summary>
        /// Type of frame area rendering for this frame
        /// </summary>
        internal EBlendOps BlendOp { get; private set; }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Initializes a new instance of the <see cref="AnimatedImages.fcTLChunk" /> class.
        /// </summary>
        /// <param name="p_Chunk">Chunk data.</param>
        internal fcTLChunk(Chunk p_Chunk)
            : base(p_Chunk)
        {
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Parses the data.
        /// </summary>
        /// <param name="p_MemoryStream">Memory stream of chunk data.</param>
        protected override void ParseData(MemoryStream p_MemoryStream)
        {
            SequenceNumber   = Helper.ConvertEndian(p_MemoryStream.ReadUInt32());
            Width            = Helper.ConvertEndian(p_MemoryStream.ReadUInt32());
            Height           = Helper.ConvertEndian(p_MemoryStream.ReadUInt32());
            XOffset          = Helper.ConvertEndian(p_MemoryStream.ReadUInt32());
            YOffset          = Helper.ConvertEndian(p_MemoryStream.ReadUInt32());
            DelayNumerator   = Helper.ConvertEndian(p_MemoryStream.ReadUInt16());
            DelayDenominator = Helper.ConvertEndian(p_MemoryStream.ReadUInt16());
            DisposeOp        = (EDisposeOps)p_MemoryStream.ReadByte();
            BlendOp          = (EBlendOps)p_MemoryStream.ReadByte();
        }
    }
}
