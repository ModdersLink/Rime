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
	/// PVZCharacterScalingComponentData, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPVZCharacterScalingComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Binding: 'PVZCharacterScalingBinding' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { CharacterScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, CharacterLocoScale: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IPVZCharacterScalingBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialCharacterScale: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float InitialCharacterScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalLocoScale: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 1.0 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float AdditionalLocoScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOutTime: 'Float32' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW2, PVZGW3.<br/>
		/// Default: 0.3 in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		float BlendOutTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendInTime: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.3 in PVZGW3.<br/>
		/// </remarks>
		float BlendInTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
