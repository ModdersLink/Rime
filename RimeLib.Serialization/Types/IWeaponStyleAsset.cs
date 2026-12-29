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
	/// WeaponStyleAsset, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IWeaponStyleAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// WeaponStyle: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		int WeaponStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimelineRef: 'BWTimelineReference' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { Timeline: null } in DAI.<br/>
		/// </remarks>
		IBWTimelineReference TimelineRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
