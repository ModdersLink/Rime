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
	/// VaultModifierVolumeEntityData, declared in Casablanca, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Walrus.<br/>
	/// </remarks>
	public interface IVaultModifierVolumeEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// Dimensions: 'Vec3' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: { x: 0.5, y: 1.5, z: 0.3 } in Casablanca, Walrus.<br/>
		/// </remarks>
		IVec3 Dimensions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ModifierType: 'VaultModifierType' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: 0 in Casablanca, Walrus.<br/>
		/// </remarks>
		VaultModifierType ModifierType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartOffset: 'Float32' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: -0.5 in Casablanca, Walrus.<br/>
		/// </remarks>
		float StartOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndOffset: 'Float32' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: 0.5 in Casablanca, Walrus.<br/>
		/// </remarks>
		float EndOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxApproachAngle: 'Float32' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: 45.0 in Casablanca, Walrus.<br/>
		/// </remarks>
		float MaxApproachAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultModifierBoxDatas: 'VaultModifierBox[]' in Casablanca, Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// </remarks>
		IList<IVaultModifierBox> VaultModifierBoxDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Walrus.<br/>
		/// Default: true in Casablanca, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResolveLinkUsingManager: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: false in Casablanca.<br/>
		/// </remarks>
		bool ResolveLinkUsingManager
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
