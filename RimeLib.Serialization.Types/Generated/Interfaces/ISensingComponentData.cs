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

/// <summary>SensingComponentData, in Havana, Venice, Warsaw.</summary>
public interface ISensingComponentData : IComponentData
{
	bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISensingSettings> Settings { get; set; }
	/// <summary>In Venice.</summary>
	bool SharedPlayerMemory { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISensingTemplateData> Template { get; set; }
	/// <summary>In Venice.</summary>
	bool UseWeaponTransform { get; set; }
}
