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

/// <summary>SaveEntityData, in Havana, Venice, Warsaw.</summary>
public interface ISaveEntityData : IEntityData
{
	bool CheckForHumanPlayer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceNotifyAllEntitiesOnLoad { get; set; }
	string LevelName { get; set; }
	string SaveFileName { get; set; }
	string SaveNameSID { get; set; }
	CtrRef<ITextureAsset> SaveScreenTexture { get; set; }
}
