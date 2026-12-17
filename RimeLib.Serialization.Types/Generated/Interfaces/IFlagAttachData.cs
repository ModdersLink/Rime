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

/// <summary>FlagAttachData, in Havana.</summary>
public interface IFlagAttachData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	bool AllowWithAttachedObjectOnBack { get; set; }
	/// <summary>In Havana.</summary>
	string BoneName { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 Offset { get; set; }
	/// <summary>In Havana.</summary>
	Vec3 Rotation { get; set; }
}
