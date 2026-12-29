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
	/// DamageZoneIdentifierList, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDamageZoneIdentifierList :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DamageZoneIdentifiers: 'DamageZoneIdentifier[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDamageZoneIdentifier?> DamageZoneIdentifiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
