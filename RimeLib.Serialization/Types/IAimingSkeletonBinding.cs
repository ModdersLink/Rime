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
	/// AimingSkeletonBinding, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IAimingSkeletonBinding
	{
		/// <remarks>
		/// _field_0x60a37c72: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef _field_0x60a37c72
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOffFactor: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef BlendOffFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOffPitchFactor: 'AntRef' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { AssetRef: null } in Glacier, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef BlendOffPitchFactor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
