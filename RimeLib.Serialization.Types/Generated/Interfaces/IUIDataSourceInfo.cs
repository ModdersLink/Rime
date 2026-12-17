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

/// <summary>UIDataSourceInfo, in Havana, Venice, Warsaw.</summary>
public interface IUIDataSourceInfo : IEbxSerializable
{
	CtrRef<IUIComponentData> DataCategory { get; set; }
	int DataKey { get; set; }
	string DataName { get; set; }
	bool UpdateOnInitialize { get; set; }
	bool UseDirectAccess { get; set; }
}
