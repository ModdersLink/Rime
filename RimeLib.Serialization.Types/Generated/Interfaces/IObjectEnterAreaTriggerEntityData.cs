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

/// <summary>ObjectEnterAreaTriggerEntityData, in Venice, Warsaw.</summary>
public interface IObjectEnterAreaTriggerEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool AutoStart { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	UpdatePass UpdatePass { get; set; }
}
