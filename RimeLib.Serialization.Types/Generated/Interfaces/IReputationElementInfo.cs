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

/// <summary>ReputationElementInfo, in Havana.</summary>
public interface IReputationElementInfo : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> BackgroundBorderStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DescriptionFontStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor IconColor { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> NameFillStyle { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> NameFontStyle { get; set; }
}
