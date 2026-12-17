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

/// <summary>SocketObjectData, in Venice.</summary>
public interface ISocketObjectData : ISocketObjectDataBase
{
	/// <summary>In Venice.</summary>
	GUID Asset1pGuid { get; set; }
	/// <summary>In Venice.</summary>
	GUID Asset1pZoomGuid { get; set; }
	/// <summary>In Venice.</summary>
	GUID Asset3pGuid { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<ICustomizedMaterialData> CustomizedMaterials { get; set; }
	/// <summary>In Venice.</summary>
	List<GUID> Variation1pGuids { get; set; }
	/// <summary>In Venice.</summary>
	List<GUID> Variation1pZoomGuids { get; set; }
	/// <summary>In Venice.</summary>
	List<GUID> Variation3pGuids { get; set; }
}
