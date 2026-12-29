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
	/// PVZGameStateCopyAntBinding, declared in PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW2, Blittable | Homogeneous | ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface IPVZGameStateCopyAntBinding
	{
		/// <remarks>
		/// CopyEnabled: 'AntRef' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef CopyEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CopyFromAntId: 'AntRef' in PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAntRef CopyFromAntId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
