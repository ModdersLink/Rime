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
	/// CharacterEntityRenderComponentData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface ICharacterEntityRenderComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// CharacterEntityRenderBinding: 'CharacterEntityRenderAnimationBinding' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Hide: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ICharacterEntityRenderAnimationBinding CharacterEntityRenderBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsRenderingOnSpawn: 'Boolean' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: true in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		bool IsRenderingOnSpawn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
