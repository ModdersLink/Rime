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
	/// QuestUISettings, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IQuestUISettings :
		ISystemSettings
	{
		/// <remarks>
		/// LocatorDataAsset: 'InWorldLocatorItemDataAsset' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IInWorldLocatorItemDataAsset? LocatorDataAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuestStatusesToIgnore: 'QuestStatus[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<QuestStatus> QuestStatusesToIgnore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectiveStatusesToIgnore: 'ObjectiveStatus[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<ObjectiveStatus> ObjectiveStatusesToIgnore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
