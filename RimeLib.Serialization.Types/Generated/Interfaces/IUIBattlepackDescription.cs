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

/// <summary>UIBattlepackDescription, in Havana, Warsaw.</summary>
public interface IUIBattlepackDescription : IUIItemDescription
{
	/// <summary>In Havana.</summary>
	string AwardReasonLabel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ImageName { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ImageSet { get; set; }
	/// <summary>In Havana.</summary>
	string ImageSetName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Label { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LineartImageName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string LineartOpenImageName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string OpenImageName { get; set; }
}
