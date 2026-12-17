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

/// <summary>StatBarInfo, in Havana.</summary>
public interface IStatBarInfo : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	UIIconState Base { get; set; }
	/// <summary>In Havana.</summary>
	UIIconState Decrease { get; set; }
	/// <summary>In Havana.</summary>
	UIIconState Increase { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> Style { get; set; }
}
