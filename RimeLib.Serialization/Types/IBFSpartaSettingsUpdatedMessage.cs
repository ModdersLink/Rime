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
	/// BFSpartaSettingsUpdatedMessage, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IBFSpartaSettingsUpdatedMessage :
		ISpartaPayload
	{
		/// <remarks>
		/// Settings: 'BFSpartaSetting[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IBFSpartaSetting> Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
