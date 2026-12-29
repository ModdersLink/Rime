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
	/// BFUIPlatoonSManagerConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIPlatoonSManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// KDStat: 'BFUIPlayerProfileStat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBFUIPlayerProfileStat? KDStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// platoonStats: 'BFUIPlatoonSStatGroup[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIPlatoonSStatGroup> platoonStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x8fdb4cd4: 'ProfileOptionData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IProfileOptionData? _field_0x8fdb4cd4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValidationData: 'BFUIPlatoonValidationData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0x9a87435a: 250, MinimumPlayers: 1, _field_0xfbba6e10: 3, _field_0x9158b093: 3, _field_0x57e80252: 3, _field_0xfc21cbc9: 4, MaximumPlayers: 100, _field_0x2efbf39b: 24 } in Glacier.<br/>
		/// </remarks>
		IBFUIPlatoonValidationData ValidationData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
