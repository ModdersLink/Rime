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
	/// MaterialBasedEffectComponentData, declared in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IMaterialBasedEffectComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// RayDirection: 'Vec3' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 RayDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideHeight: 'Float32' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float OverrideHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Material: 'MaterialDecl' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { Packed: 0 } in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Snapping: 'SnapType' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		SnapType Snapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RayDistance: 'Float32' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float RayDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxInstances: 'Int32' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 1 in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int MaxInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectParameters: 'EffectParameter[]' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IEffectParameter?> EffectParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoStart: 'Boolean' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool AutoStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPlayerOnly: 'Boolean' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool LocalPlayerOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformEffectWithComponent: 'Boolean' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool TransformEffectWithComponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseRayCast: 'Boolean' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool UseRayCast
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnEffectOnLookupLocation: 'Boolean' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: false in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SpawnEffectOnLookupLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeeThrough: 'Boolean' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool SeeThrough
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Penetrable: 'Boolean' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Penetrable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludeTerrain: 'Boolean' in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: true in Casablanca, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool IncludeTerrain
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
