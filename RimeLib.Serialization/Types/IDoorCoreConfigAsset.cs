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
	/// DoorCoreConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDoorCoreConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// TransitionDamageMaterial: 'MaterialDecl' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Packed: 0 } in Glacier.<br/>
		/// </remarks>
		IMaterialDecl TransitionDamageMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionDamage: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float TransitionDamage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransitionDamageQueryPreset: 'PhysicsQueryPreset' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1633994781 in Glacier.<br/>
		/// </remarks>
		PhysicsQueryPreset TransitionDamageQueryPreset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
