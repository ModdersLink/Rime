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
	/// DamageTriggerEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// Default of GamePhysicsEntityData.IsTraversable: false in Tunguska.<br/>
	/// Default of GamePhysicsEntityData.IsCharacterCollidable: false in Tunguska.<br/>
	/// </remarks>
	public interface IDamageTriggerEntityData :
		ISpatialEntityData,
		IGamePhysicsEntityData
	{
		/// <remarks>
		/// Material: 'MaterialDecl' in Casablanca.<br/>
		/// Flags: Blittable in Casablanca.<br/>
		/// Default: { Packed: 0 } in Casablanca.<br/>
		/// </remarks>
		IMaterialDecl Material
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealth: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 100.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float MaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.25 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageThreshold: 'Float32' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: 0.0 in Casablanca, Tunguska.<br/>
		/// </remarks>
		float DamageThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		new bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetOnDestroyed: 'Boolean' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Tunguska.<br/>
		/// Default: true in Casablanca, Tunguska.<br/>
		/// </remarks>
		bool ResetOnDestroyed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CheckOcclusion: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool CheckOcclusion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
