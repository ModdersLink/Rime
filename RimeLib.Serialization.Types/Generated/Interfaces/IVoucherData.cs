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

/// <summary>VoucherData, in Havana.</summary>
public interface IVoucherData : ITalliedConsumableData
{
	/// <summary>In Havana.</summary>
	List<uint> SubCategoryIdentifiers { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> UnlockIdentifiers { get; set; }
}
