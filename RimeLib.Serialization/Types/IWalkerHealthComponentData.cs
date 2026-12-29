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
	/// WalkerHealthComponentData, declared in Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IWalkerHealthComponentData :
		IWSVehicleHealthComponentData
	{
		/// <remarks>
		/// TranslationOffset: 'Vec3' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec3 TranslationOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WalkerHealthSignals: 'WalkerHealthBinding' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Walrus, none in Whiteshark.<br/>
		/// Default: { Die: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IWalkerHealthBinding WalkerHealthSignals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeakSpotMaterial: 'MaterialDecl' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Walrus, Whiteshark.<br/>
		/// Default: { Packed: 0 } in Walrus, Whiteshark.<br/>
		/// </remarks>
		IMaterialDecl WeakSpotMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeakSpotDamageMultiplier: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 1.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float WeakSpotDamageMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotationXaxis: 'Float32' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: 0.0 in Walrus, Whiteshark.<br/>
		/// </remarks>
		float RotationXaxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableWeakSpotPlaneCheck: 'Boolean' in Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus, Whiteshark.<br/>
		/// Default: true in Walrus, Whiteshark.<br/>
		/// </remarks>
		bool EnableWeakSpotPlaneCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
