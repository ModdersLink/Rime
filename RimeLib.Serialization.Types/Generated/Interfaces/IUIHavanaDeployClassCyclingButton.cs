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

/// <summary>UIHavanaDeployClassCyclingButton, in Havana.</summary>
public interface IUIHavanaDeployClassCyclingButton : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ButtonStyle { get; set; }
	/// <summary>In Havana.</summary>
	string ElementName { get; set; }
	/// <summary>In Havana.</summary>
	List<int> InputActions { get; set; }
	/// <summary>In Havana.</summary>
	IUIElementText Text { get; set; }
}
