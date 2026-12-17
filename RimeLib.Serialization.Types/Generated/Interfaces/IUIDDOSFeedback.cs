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

/// <summary>UIDDOSFeedback, in Havana.</summary>
public interface IUIDDOSFeedback : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	List<IUIDDOSCircleLayer> Circles { get; set; }
	/// <summary>In Havana.</summary>
	List<IUIDDOSImageLayer> Images { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> LifetimeStyle { get; set; }
}
