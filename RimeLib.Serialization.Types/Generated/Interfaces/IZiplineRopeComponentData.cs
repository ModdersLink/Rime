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

/// <summary>ZiplineRopeComponentData, in Havana.</summary>
public interface IZiplineRopeComponentData : IGameComponentData
{
	/// <summary>In Havana.</summary>
	float PhantomRadius { get; set; }
	/// <summary>In Havana.</summary>
	float PhantomSafezoneDistance { get; set; }
	/// <summary>In Havana.</summary>
	float StartHeightOffset { get; set; }
}
