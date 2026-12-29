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
	/// _type_0x414b1753, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface I_type_0x414b1753 :
		IAISteeringBehaviorData
	{
		/// <remarks>
		/// NavigationOverrides: 'AINavigationOverrides' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { OverrideAllowedAreaIdMask: 0, AllowedLinkUsageFlagsMask: 4294967295, OverrideAllowedLinkUsageFlagsMask: 0, AllowedAreaUsageFlagsMask: 4294967295, AllowedAreaIdMask: 4294967295, OverrideAllowedAreaUsageFlagsMask: 0, _field_0x004acb60: true } in Glacier.<br/>
		/// </remarks>
		IAINavigationOverrides NavigationOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAheadDistance: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 2.0 in Glacier.<br/>
		/// </remarks>
		float LookAheadDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
