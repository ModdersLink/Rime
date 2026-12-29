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
	/// UIJournalQuestDataBinding, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUIJournalQuestDataBinding :
		IUIJournalSystemDataBinding
	{
		/// <remarks>
		/// UIJournalHeaderText: 'UIDataSourceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI.<br/>
		/// </remarks>
		IUIDataSourceInfo UIJournalHeaderText
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
