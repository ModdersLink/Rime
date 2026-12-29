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
	/// MobilityComponentData, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IMobilityComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// StuckTextColor: 'Vec3' in PVZGW1.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW1.<br/>
		/// Default: { x: 0.059, y: 0.584, z: 0.0 } in PVZGW1.<br/>
		/// </remarks>
		IVec3 StuckTextColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckMessage: 'CString' in PVZGW1.<br/>
		/// Flags: LayoutImmutable in PVZGW1.<br/>
		/// Default: "STUCK" in PVZGW1.<br/>
		/// </remarks>
		string StuckMessage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StuckMessageFrequency: 'Float32' in PVZGW1.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1.<br/>
		/// Default: 2.0 in PVZGW1.<br/>
		/// </remarks>
		float StuckMessageFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
