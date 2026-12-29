///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// HighValuePointEntityData, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW3.<br/>
	/// </remarks>
	public interface IHighValuePointEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// HVPData: 'HighValuePointInfo' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// Default: { CategoriesToInclude: { Categories: null, Parents: null }, HighValuePointTypesMask: 0, Weight: 1.0 } in PVZGW3.<br/>
		/// </remarks>
		IHighValuePointInfo HVPData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartEnabled: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: true in PVZGW3.<br/>
		/// </remarks>
		bool StartEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
