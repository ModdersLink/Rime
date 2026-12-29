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
	/// NFSVehicleItemRenderingComponentData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface INFSVehicleItemRenderingComponentData :
		INFSItemRenderingComponentData
	{
		/// <remarks>
		/// AmbientShadowMasks: 'Vec4' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Excalibur.<br/>
		/// </remarks>
		IVec4 AmbientShadowMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lights: 'NFSVehicleLightInfoData[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<INFSVehicleLightInfoData> Lights
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDayTime: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsDayTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInTunnel: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsInTunnel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
