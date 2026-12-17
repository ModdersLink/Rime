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

/// <summary>MeleeTriggerEntityData, in Venice, Warsaw.</summary>
public interface IMeleeTriggerEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	LinearTransform ConnectTransform { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool MeleeEnabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IAntEnumeration> MeleeType { get; set; }
}
