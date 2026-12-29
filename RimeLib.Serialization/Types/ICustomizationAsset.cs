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
	/// CustomizationAsset, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface ICustomizationAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ResolvedUnlockContainer: 'UnlockContainer' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { UnlockIdentifiers: null } in Casablanca.<br/>
		/// </remarks>
		IUnlockContainer ResolvedUnlockContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Identifier: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// </remarks>
		uint Identifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
