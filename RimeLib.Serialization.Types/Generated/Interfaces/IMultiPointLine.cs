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

/// <summary>MultiPointLine, in Havana.</summary>
public interface IMultiPointLine : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	List<IMultiPointLinePoint> Points { get; set; }
}
