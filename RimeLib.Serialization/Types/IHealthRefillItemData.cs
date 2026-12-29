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
	/// HealthRefillItemData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// Default of GstItemData.Quantity: -1 in Excalibur.<br/>
	/// Default of GstItemData.Optional: true in Excalibur.<br/>
	/// </remarks>
	public interface IHealthRefillItemData :
		IPerformanceModificationItemData,
		IActiveSpecialItemData
	{
		/// <remarks>
		/// HealthRegain: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.1 in Roboto.<br/>
		/// </remarks>
		float HealthRegain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
