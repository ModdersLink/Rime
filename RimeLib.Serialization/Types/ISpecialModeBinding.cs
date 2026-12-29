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
	/// SpecialModeBinding, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface ISpecialModeBinding
	{
		/// <remarks>
		/// SpecialModeEnterTime: 'AntRef' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1.<br/>
		/// </remarks>
		IAntRef SpecialModeEnterTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialModeExitTime: 'AntRef' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1.<br/>
		/// </remarks>
		IAntRef SpecialModeExitTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveSpecialMode: 'AntRef' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef ActiveSpecialMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialModeIsEntering: 'AntRef' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef SpecialModeIsEntering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialModeIsReady: 'AntRef' in PVZGW1.<br/>
		/// Flags: Blittable in PVZGW1.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW1.<br/>
		/// </remarks>
		IAntRef SpecialModeIsReady
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialModeAnimSpeed: 'AntRef' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef SpecialModeAnimSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
