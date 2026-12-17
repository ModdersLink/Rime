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

/// <summary>CharacterCustomizationComponentData, in Havana, Venice, Warsaw.</summary>
public interface ICharacterCustomizationComponentData : IComponentData
{
	CtrRef<IMeshLodGroup> SharedLodGroup { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ICharacterSocketListAsset> SocketList { get; set; }
}
