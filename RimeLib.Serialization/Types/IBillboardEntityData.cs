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
	/// BillboardEntityData, declared in Excalibur, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, PVZGW2, PVZGW3.<br/>
	/// Default of CollectableEntityData.CollectableType: 1 in Excalibur.<br/>
	/// Default of CollectableEntityData.MiniMapPoiType: 22 in Excalibur.<br/>
	/// </remarks>
	public interface IBillboardEntityData :
		ISmashableEntityData,
		IEntityData
	{
		/// <remarks>
		/// AutoCycle: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool AutoCycle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewOnly: 'Boolean' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool NewOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
