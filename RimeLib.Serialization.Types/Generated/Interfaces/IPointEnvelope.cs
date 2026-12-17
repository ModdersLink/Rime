///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>PointEnvelope, in Venice, Warsaw.</summary>
public interface IPointEnvelope : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	List<IPointEnvelopePoint> Points { get; set; }
}
