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
	/// BWAbilitiesUIBinding, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IBWAbilitiesUIBinding :
		IUIDataBinding
	{
		/// <remarks>
		/// BattleMenuIconNames: 'UIDataSourceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI.<br/>
		/// </remarks>
		IUIDataSourceInfo BattleMenuIconNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityTreeInfo: 'UIDataSourceInfo' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { DataName: "", DataCategory: null, DataKey: 0, UseDirectAccess: false, UpdateOnInitialize: true } in DAI.<br/>
		/// </remarks>
		IUIDataSourceInfo AbilityTreeInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
