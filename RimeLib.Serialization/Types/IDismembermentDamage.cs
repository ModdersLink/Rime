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
	/// DismembermentDamage, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IDismembermentDamage :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DismembermentDamageEntry: 'DismembermentDamageEntry[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IDismembermentDamageEntry> DismembermentDamageEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultDamageOvertime: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 15.0 in Beyond.<br/>
		/// </remarks>
		float DefaultDamageOvertime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
