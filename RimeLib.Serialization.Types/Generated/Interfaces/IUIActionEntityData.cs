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

/// <summary>UIActionEntityData, in Havana, Warsaw.</summary>
public interface IUIActionEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IAsset> ActionAsset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int ActionKey { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> Params { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyParams { get; set; }
}
