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
	/// AudioRaycastInfoEntityData, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IAudioRaycastInfoEntityData :
		IEntityData
	{
		/// <remarks>
		/// UseDefaultMaterialWhenNoMaterial: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool UseDefaultMaterialWhenNoMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerOnPropertyChange: 'Boolean' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		bool TriggerOnPropertyChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputRaycastResult: 'RaycastEntityResult' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { StartPos: { x: 0.0, y: 0.0, z: 0.0 }, HitPos: { x: 0.0, y: 0.0, z: 0.0 }, Normal: { x: 0.0, y: 0.0, z: 0.0 }, Material: 0, Lambda: 0.0, Distance: 0.0, HasHit: false, IsTerrainHit: false } in Casablanca, Walrus, { StartPos: { X: 0.0, Y: 0.0, Z: 0.0 }, Normal: { X: 0.0, Y: 0.0, Z: 0.0 }, HitPos: { X: 0.0, Y: 0.0, Z: 0.0 }, Lambda: 0.0, Distance: 0.0, Material: 0, HasHit: false, IsTerrainHit: false } in Glacier, { StartPos: { X: 0.0, Y: 0.0, Z: 0.0 }, HitPos: { X: 0.0, Y: 0.0, Z: 0.0 }, Normal: { X: 0.0, Y: 0.0, Z: 0.0 }, Distance: 0.0, Material: 0, Lambda: 0.0, HasHit: false, IsTerrainHit: false } in Kingston.<br/>
		/// </remarks>
		IRaycastEntityResult InputRaycastResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
