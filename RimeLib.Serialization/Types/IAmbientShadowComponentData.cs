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
	/// AmbientShadowComponentData, declared in Excalibur, Genesis, Glacier, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Glacier, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IAmbientShadowComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of AmbientShadowComponentData.Shadow, which differs between games.
		/// </summary>
		/// <remarks>
		/// IShadowVolumeEntityData?: 'ShadowVolumeEntityData' from Genesis.<br/>
		/// IDecalVolumeEntityData?: 'DecalVolumeEntityData' from Jupiter.<br/>
		/// </remarks>
		public union ShadowUnion(IShadowVolumeEntityData?, IDecalVolumeEntityData?);

		/// <remarks>
		/// UserMasks: 'Vec4' in Excalibur, Glacier, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto, Blittable in Glacier.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Excalibur, Roboto, { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 } in Glacier.<br/>
		/// </remarks>
		IVec4 UserMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderChannel: 'UInt32' in Excalibur, Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Blittable in Glacier.<br/>
		/// Default: 0 in Excalibur, Glacier.<br/>
		/// </remarks>
		uint ShaderChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shadow: 'ShadowVolumeEntityData' in Genesis, 'DecalVolumeEntityData' in Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		ShadowUnion Shadow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xdf594b76: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 1.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 _field_0xdf594b76
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientShadowTemplate: 'AmbientShadowTemplateData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IAmbientShadowTemplateData? AmbientShadowTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EsInstanceKey: 'UInt64' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		ulong EsInstanceKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe6bdfc4c: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 90.0 in Glacier.<br/>
		/// </remarks>
		float _field_0xe6bdfc4c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingDistance: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 50.0 in Glacier.<br/>
		/// </remarks>
		float CullingDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7ab937f8: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x7ab937f8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2684c2ae: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0x2684c2ae
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
