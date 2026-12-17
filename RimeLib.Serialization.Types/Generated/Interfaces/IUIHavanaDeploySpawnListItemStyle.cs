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

/// <summary>UIHavanaDeploySpawnListItemStyle, in Havana.</summary>
public interface IUIHavanaDeploySpawnListItemStyle : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> FillData { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> FontStyle { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementColor TextColor { get; set; }
}
