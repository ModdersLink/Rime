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
	/// PVZAntBinding, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IPVZAntBinding
	{
		/// <remarks>
		/// SpecialMode: 'AntRef' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1.<br/>
		/// </remarks>
		IAntRef SpecialMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialModeIsEntering: 'AntRef' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1.<br/>
		/// </remarks>
		IAntRef SpecialModeIsEntering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Spikeweeded: 'AntRef' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef Spikeweeded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSuperJump: 'AntRef' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef IsSuperJump
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Knockback: 'AntRef' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef Knockback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
