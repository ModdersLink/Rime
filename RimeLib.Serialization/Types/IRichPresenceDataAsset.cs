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
	/// RichPresenceDataAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IRichPresenceDataAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Strings: 'RichPresenceString[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IRichPresenceString?> Strings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
