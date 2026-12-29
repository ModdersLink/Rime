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
	/// EcoQuestBeatData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEcoQuestBeatData :
		IEcoQuestStatusBeatData
	{
		/// <remarks>
		/// ImplicitQuests: 'DebugSkipImplicitQuest[]' in Morrison.<br/>
		/// Flags: Homogeneous in Morrison.<br/>
		/// </remarks>
		IList<IDebugSkipImplicitQuest> ImplicitQuests
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegistrationRule: 'DataProviderAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDataProviderAsset? RegistrationRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
