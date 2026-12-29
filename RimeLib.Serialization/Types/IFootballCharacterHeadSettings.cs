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
	/// FootballCharacterHeadSettings, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballCharacterHeadSettings :
		ISystemSettings
	{
		/// <remarks>
		/// RoleCanUseMorphHead: 'CharacterRoleType_DBE[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<CharacterRoleType_DBE> RoleCanUseMorphHead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemplateDataForMorphHead: 'FootballRenderHeadTemplateData[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IFootballRenderHeadTemplateData?> TemplateDataForMorphHead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultItemAssetNameForCustomizedHead: 'CString' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		string DefaultItemAssetNameForCustomizedHead
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
