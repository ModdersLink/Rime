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
	/// ServiceStationEntityData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// Default of CollectableEntityData.CollectableType: 8 in Excalibur.<br/>
	/// Default of CollectableEntityData.MiniMapPoiType: 6 in Excalibur.<br/>
	/// Default of CollectableEntityData.HideOnCollected: false in Excalibur.<br/>
	/// Default of CollectableEntityData.OnDiscoverStopUpdate: false in Excalibur.<br/>
	/// </remarks>
	public interface IServiceStationEntityData :
		ICollectableEntityData
	{
		/// <remarks>
		/// ServiceStationAsset: 'ServiceStationAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IServiceStationAsset? ServiceStationAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Refuel: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool Refuel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Repair: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: true in Excalibur.<br/>
		/// </remarks>
		bool Repair
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
