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

/// <summary>EorAwardsStyle, in Havana.</summary>
public interface IEorAwardsStyle : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HeaderFillData { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> HeaderFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor InfoTextColor { get; set; }
}
