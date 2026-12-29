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
	/// RadialTriggerEntityData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IRadialTriggerEntityData :
		ISpatialEntityData,
		IPVZTriggerEntityData
	{
		/// <remarks>
		/// TriggerData: 'RadialTriggerData' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2.<br/>
		/// Default: { Radius: 0.0, RunOnce: true } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IRadialTriggerData TriggerData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxTransformDistance: 'Float32' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 2.0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float MaxTransformDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseMaxTransformDistance: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: false in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool UseMaxTransformDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: true in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		new bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
