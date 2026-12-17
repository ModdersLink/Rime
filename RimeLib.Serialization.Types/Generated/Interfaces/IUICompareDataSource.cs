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

/// <summary>UICompareDataSource, in Havana, Warsaw.</summary>
public interface IUICompareDataSource : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string CompareValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IUIComponentData> DataCategory { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int DataKey { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SchematicsProperty { get; set; }
}
