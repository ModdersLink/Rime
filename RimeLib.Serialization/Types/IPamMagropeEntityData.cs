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
	/// PamMagropeEntityData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamMagropeEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// GraphicsOffset: 'Vec3' in Pamplona.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Pamplona.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Pamplona.<br/>
		/// </remarks>
		IVec3 GraphicsOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MagropeType: 'FBMagropeType' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		FBMagropeType MagropeType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 5.0 in Pamplona.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalStretch: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 1.0 in Pamplona.<br/>
		/// </remarks>
		float VerticalStretch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Triggers: 'PamMagropeTrigger[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamMagropeTrigger> Triggers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: true in Pamplona.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
