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

/// <summary>BasicPoolInfo, in Havana.</summary>
public interface IBasicPoolInfo : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	RarenessLevel RarenessLevel { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> UnlockIdentifiers { get; set; }
}
