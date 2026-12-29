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
	/// VaultComponentData, declared in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IVaultComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// StartHeightMax: 'Float32' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 1.55 in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float StartHeightMax
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartHeightMin: 'Float32' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: 0.6 in Havana, 0.8 in Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		float StartHeightMin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'VaultBinding' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw, Whiteshark, Blittable in Incom, Walrus.<br/>
		/// Default: { VaultActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultCancel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultDepthDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultEndHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultStartDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultStartHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, Incom, Walrus, Warsaw, Whiteshark, { VaultActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultCancel: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultDepthDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultEndHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultStartDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultStartHeight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, VaultType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsSprinting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska.<br/>
		/// </remarks>
		IVaultBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding1pOnly: 'Vault1pOnlyBinding' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw, Whiteshark, Blittable in Incom, Walrus.<br/>
		/// Default: { IsVaulting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVault1pOnlyBinding Binding1pOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding3pOnly: 'Vault3pOnlyBinding' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Havana, Tunguska, Warsaw, Whiteshark, Blittable in Incom, Walrus.<br/>
		/// Default: { IsVaulting: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IVault3pOnlyBinding Binding3pOnly
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VaultThroughMaterial: 'MaterialDecl' in Havana.<br/>
		/// Flags: Blittable in Havana.<br/>
		/// Default: { Packed: 0 } in Havana.<br/>
		/// </remarks>
		IMaterialDecl VaultThroughMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistance: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 2.0 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DetectDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DetectDistanceMoving: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 2.5 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float DetectDistanceMoving
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HighVaultThreshold: 'Float32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 1.5 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		float HighVaultThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicksUp: 'UInt32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 17 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint TicksUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicksUpHigh: 'UInt32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 40 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint TicksUpHigh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicksOver: 'UInt32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 20 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint TicksOver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TicksOverHigh: 'UInt32' in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 45 in Incom, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		uint TicksOverHigh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
